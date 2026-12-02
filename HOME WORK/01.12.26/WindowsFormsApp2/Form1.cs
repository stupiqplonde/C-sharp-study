using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        Thread Sender = new Thread(new ThreadStart(multicastSend));

        const int Port = 5000;
        const int MaxRequests = 10;
        const int WindowSeconds = 3600;

        static TcpListener listener;
        static readonly object limitLock = new object();
        static readonly Dictionary<string, Queue<DateTime>> requestLog = new Dictionary<string, Queue<DateTime>>();

        static readonly Dictionary<string, string> ingredients = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "курица", "chicken" }, { "куриное", "chicken" }, { "помидор", "tomato" }, { "помидоры", "tomato" },
            { "томат", "tomato" }, { "картофель", "potato" }, { "картошка", "potato" }, { "лук", "onion" },
            { "чеснок", "garlic" }, { "сыр", "cheese" }, { "яйцо", "egg" }, { "яйца", "egg" },
            { "мука", "flour" }, { "масло", "oil" }, { "соль", "salt" }, { "перец", "pepper" },
            { "рис", "rice" }, { "паста", "pasta" }, { "говядина", "beef" }, { "свинина", "pork" },
            { "рыба", "fish" }, { "креветки", "prawns" }, { "шпинат", "spinach" }, { "морковь", "carrot" },
            { "грибы", "mushroom" }, { "брокколи", "broccoli" }, { "бананы", "banana" }, { "яблоки", "apple" }, {"молоко", "milk"}
        };

        static event Action<string> Log;

        public Form1()
        {
            InitializeComponent();
            Sender.IsBackground = true;
            Sender.Start();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            button1.Text = "Запустить";
            button2.Text = "Остановить";
            Log += OnLog;

            AddLog("Сервер рецептов. Порт " + Port + ". Лимит: " + MaxRequests + " запросов в час.");
        }

        void OnLog(string text)
        {
            if (textBox1.InvokeRequired)
            {
                textBox1.BeginInvoke(new Action<string>(OnLog), text);
                return;
            }
            textBox1.AppendText(text + Environment.NewLine);
        }

        static void AddLog(string text)
        {
            Action<string> h = Log;
            if (h != null) h(text);
        }

        static void multicastSend()
        {
            StartServer();
        }

        static void StartServer()
        {
            try
            {
                if (listener != null) return;

                listener = new TcpListener(IPAddress.Any, Port);
                listener.Start();
                AddLog("Сервер запущен на порту " + Port);

                while (listener != null)
                {
                    TcpClient client = listener.AcceptTcpClient();
                    Thread t = new Thread(() => HandleClient(client));
                    t.IsBackground = true;
                    t.Start();
                }
            }
            catch (Exception ex)
            {
                AddLog("Ошибка сервера: " + ex.Message);
            }
        }

        static void HandleClient(TcpClient client)
        {
            string ip = ((IPEndPoint)client.Client.RemoteEndPoint).Address.ToString();
            AddLog("Подключился клиент " + ip);

            using (client)
            using (NetworkStream ns = client.GetStream())
            using (var reader = new StreamReader(ns, Encoding.UTF8))
            using (var writer = new StreamWriter(ns, new UTF8Encoding(false)) { AutoFlush = true })
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    line = line.Trim();
                    if (line.Equals("EXIT", StringComparison.OrdinalIgnoreCase)) break;

                    if (!AllowRequest(ip))
                    {
                        writer.WriteLine("ОШИБКА: превышен лимит: " + MaxRequests + " запросов в час.");
                        writer.WriteLine("END");
                        continue;
                    }

                    string[] products = line.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(p => p.Trim().ToLowerInvariant())
                        .Where(p => p.Length > 0)
                        .ToArray();

                    string answer = FindRecipes(products);
                    writer.WriteLine(answer);
                    writer.WriteLine("END");
                }
            }

            AddLog("Клиент " + ip + " отключился.");
        }

        static bool AllowRequest(string ip)
        {
            lock (limitLock)
            {
                DateTime now = DateTime.Now;
                Queue<DateTime> q;
                if (!requestLog.TryGetValue(ip, out q))
                {
                    q = new Queue<DateTime>();
                    requestLog[ip] = q;
                }

                while (q.Count > 0 && (now - q.Peek()).TotalSeconds > WindowSeconds)
                {
                    q.Dequeue();
                }

                if (q.Count >= MaxRequests) return false;

                q.Enqueue(now);
                return true;
            }
        }

        static string FindRecipes(string[] products)
        {
            if (products.Length == 0)
                return "Введите продукты через запятую";

            HashSet<string> ids = null;
            var names = new Dictionary<string, string>();

            foreach (string product in products)
            {
                string ingredient;
                if (!ingredients.TryGetValue(product, out ingredient)) ingredient = product;

                string json = Download("https://www.themealdb.com/api/json/v1/1/filter.php?i=" +
                                       Uri.EscapeDataString(ingredient));
                if (json.Length == 0) return "Не удалось получить данные от API";

                Dictionary<string, string> found = ParseRecipes(json);
                if (found.Count == 0) return "По продукту '" + product + "' рецепты не найдены";

                foreach (var kv in found) names[kv.Key] = kv.Value;
                if (ids == null) ids = new HashSet<string>(found.Keys);
                else ids.IntersectWith(found.Keys);
            }

            if (ids == null || ids.Count == 0)
                return "Рецепты со всеми указанными продуктами не найдены";

            var sb = new StringBuilder();
            sb.Append("Найдено рецептов: ").Append(ids.Count);
            foreach (string id in ids)
            {
                sb.AppendLine();
                sb.Append("- ").Append(names[id]);
            }
            return sb.ToString();
        }

        static Dictionary<string, string> ParseRecipes(string json)
        {
            var result = new Dictionary<string, string>();

            foreach (Match m in Regex.Matches(json, @"\{[^{}]*\}"))
            {
                Match id = Regex.Match(m.Value, @"""idMeal"":""(\d+)""");
                Match name = Regex.Match(m.Value, @"""strMeal"":""([^""]*)""");
                if (id.Success && name.Success)
                {
                    result[id.Groups[1].Value] = Regex.Unescape(name.Groups[1].Value);
                }
            }

            return result;
        }

        static string Download(string url)
        {
            for (int attempt = 1; attempt <= 2; attempt++)
            {
                try
                {
                    var request = (HttpWebRequest)WebRequest.Create(url);
                    request.Timeout = 15000;
                    request.ReadWriteTimeout = 15000;

                    using (var response = (HttpWebResponse)request.GetResponse())
                    using (Stream stream = response.GetResponseStream())
                    using (var reader = new StreamReader(stream, Encoding.UTF8))
                    {
                        return reader.ReadToEnd();
                    }
                }
                catch (Exception ex)
                {
                    AddLog("Ошибка API (попытка " + attempt + "): " + ex.Message);
                }
            }

            return "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StartServer();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (listener != null)
                {
                    listener.Stop();
                    listener = null;
                    AddLog("Сервер остановлен");
                }
            }
            catch (Exception ex)
            {
                AddLog("Ошибка: " + ex.Message);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
