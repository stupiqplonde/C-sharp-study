using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        Thread listen;

        TcpClient client;
        volatile StreamReader reader;
        volatile StreamWriter writer;

        public Form1()
        {
            InitializeComponent();
            listen = new Thread(new ThreadStart(Listner));
            listen.IsBackground = true;
            listen.Start();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            this.Text = "Клиент рецептов";
            textBox2.Text = "курица, помидор";

            Append("Пример запроса: курица,помидор)");

            try
            {
                Connect();
            }
            catch (Exception ex)
            {
                Append("Не удалось подключиться к серверу: " + ex.Message);
            }
        }

        void Connect()
        {
            client = new TcpClient();
            client.Connect("127.0.0.1", 5000);

            NetworkStream ns = client.GetStream();
            reader = new StreamReader(ns, Encoding.UTF8);
            writer = new StreamWriter(ns, new UTF8Encoding(false)) { AutoFlush = true };

            Append("Подключено к серверу 127.0.0.1:5000");
        }

        void Append(string text)
        {
            if (textBox1.InvokeRequired)
            {
                textBox1.BeginInvoke(new Action<string>(Append), text);
                return;
            }

            textBox1.AppendText(text + Environment.NewLine);
        }

        void Listner()
        {
            while (!this.IsHandleCreated)
            {
                Thread.Sleep(100);
            }

            while (true)
            {
                StreamReader r = reader;
                if (r == null)
                {
                    Thread.Sleep(100);
                    continue;
                }

                try
                {
                    string line = r.ReadLine();
                    if (line == null)
                    {
                        Thread.Sleep(100);
                        continue;
                    }

                    if (line == "END")
                    {
                        Append("конец ответа");
                        continue;
                    }

                    Append(line);
                }
                catch
                {
                    Thread.Sleep(100);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (client == null || !client.Connected)
                {
                    Connect();
                }

                string request = textBox2.Text.Trim();
                if (request.Length == 0)
                {
                    Append("Введите продукты через запятую");
                    return;
                }

                writer.WriteLine(request);
                writer.Flush();
                Append("Запрос: " + request);
            }
            catch (Exception ex)
            {
                Append("Ошибка: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (writer != null)
                {
                    writer.WriteLine("EXIT");
                    writer.Flush();
                }

                if (client != null)
                {
                    client.Close();
                }
            }
            catch
            {
            }

            client = null;
            reader = null;
            writer = null;
            Append("Отключено от сервера");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
