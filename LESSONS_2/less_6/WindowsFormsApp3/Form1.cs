using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        Thread listen;
        static readonly object idLock = new object();
        static string _clientId;
        static volatile string subscriptionType = "ALL";

        public Form1()
        {
            InitializeComponent();
            listen = new Thread(new ThreadStart(Listner));
            listen.IsBackground = true;
            listen.Start();
        }

        static string ClientId
        {
            get
            {
                lock (idLock)
                {
                    if (_clientId == null)
                    {
                        _clientId = NextClientId();
                    }
                    return _clientId;
                }
            }
        }

        static string NextClientId()
        {
            string path = Path.Combine(Path.GetTempPath(), "MessageClientCounter.txt");

            using (var mutex = new Mutex(false, "MessageClientCounterMutex"))
            {
                try
                {
                    mutex.WaitOne();
                }
                catch (AbandonedMutexException)
                {

                }

                try
                {
                    int number = 1;
                    if (File.Exists(path))
                    {
                        int current;
                        if (int.TryParse(File.ReadAllText(path).Trim(), out current))
                        {
                            number = current + 1;
                        }
                    }

                    File.WriteAllText(path, number.ToString());
                    return number.ToString();
                }
                finally
                {
                    mutex.ReleaseMutex();
                }
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            this.Text = "Клиент (" + ClientId + ") — получение сообщений";
            textBox1.AppendText("Мой ID для сервера: " + ClientId + Environment.NewLine);
            textBox1.AppendText("Подписка (ALL / NEWS / SPORT): " + subscriptionType + Environment.NewLine);
            textBox2.Text = subscriptionType;
        }

        delegate void AppendText(string text);
        void AppendTextProc(string text)
        {
            textBox1.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + text + Environment.NewLine);
        }

        void Listner()
        {
            while (!this.IsHandleCreated)
            {
                Thread.Sleep(100);
            }

            Socket soc = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            soc.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);

            IPEndPoint ipep = new IPEndPoint(IPAddress.Any, 4567);
            soc.Bind(ipep);

            IPAddress ip = IPAddress.Parse("224.5.5.5");
            soc.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.AddMembership, new MulticastOption(ip, IPAddress.Any));

            byte[] buff = new byte[4096];
            while (true)
            {
                int count = soc.Receive(buff);
                string raw = Encoding.UTF8.GetString(buff, 0, count);

                string type;
                string body;
                int sep = raw.IndexOf('|');
                if (sep < 0)
                {
                    type = "ALL";
                    body = raw;
                }
                else
                {
                    type = raw.Substring(0, sep).ToUpper();
                    body = raw.Substring(sep + 1);
                }

                if (type == "REMOVE")
                {
                    if (body == ClientId)
                    {
                        this.Invoke(new AppendText(AppendTextProc),
                            "Вы удалены из рассылки администратором.");
                        break;
                    }
                    break;
                }

                if (type == "EMERGENCY")
                {
                    this.Invoke(new AppendText(AppendTextProc), "[ЭКСТРЕННО] " + body);
                    continue;
                }

                if (type == "ALL" || subscriptionType == "ALL" || subscriptionType == type)
                {
                    this.Invoke(new AppendText(AppendTextProc), "[" + type + "] " + body);
                }
            }

            soc.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            string value = textBox2.Text.Trim().ToUpper();
            subscriptionType = value.Length == 0 ? "ALL" : value;
        }
    }
}
