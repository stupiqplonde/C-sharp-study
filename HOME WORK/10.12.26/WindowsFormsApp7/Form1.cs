using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace WindowsFormsApp7
{
    public partial class Form1 : Form
    {
        TcpListener listener;
        TcpClient client;
        StreamReader reader;
        StreamWriter writer;
        Random rnd = new Random();
        bool connected = false;
        string[] phrases = { "Привет", "Как дела", "Что нового", "Интересно", "Понятно", "Расскажи еще", "Хорошо", "Согласен", "Не знаю", "Хм любопытно" };

        public Form1()
        {
            InitializeComponent();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            try
            {
                int port = int.Parse(textBoxPort.Text);
                listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
                Log("Сервер запущен на порту " + port);
                buttonStart.Enabled = false;
                Thread t = new Thread(AcceptClient);
                t.IsBackground = true;
                t.Start();
            }
            catch (Exception ex)
            {
                Log("Ошибка " + ex.Message);
            }
        }

        private void AcceptClient()
        {
            try
            {
                client = listener.AcceptTcpClient();
                reader = new StreamReader(client.GetStream(), Encoding.UTF8);
                writer = new StreamWriter(client.GetStream(), Encoding.UTF8);
                writer.AutoFlush = true;
                connected = true;
                Log("Клиент подключился");
                Thread t = new Thread(ReadMessages);
                t.IsBackground = true;
                t.Start();
            }
            catch (Exception ex)
            {
                Log("Ошибка " + ex.Message);
            }
        }

        private void ReadMessages()
        {
            try
            {
                while (connected)
                {
                    string msg = reader.ReadLine();
                    if (msg == null) break;
                    Log("Клиент " + msg);
                    if (msg == "Bye")
                    {
                        Log("Соединение закрыто");
                        CloseConnection();
                        return;
                    }
                    if (checkBoxComputer.Checked)
                    {
                        Thread.Sleep(400);
                        string reply = phrases[rnd.Next(phrases.Length)];
                        writer.WriteLine(reply);
                        Log("Сервер " + reply);
                    }
                }
            }
            catch
            {
            }
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            if (!connected) return;
            string msg = textBoxMessage.Text;
            if (msg.Length == 0) return;
            try
            {
                writer.WriteLine(msg);
                Log("Сервер " + msg);
                textBoxMessage.Clear();
                if (msg == "Bye")
                {
                    Log("Соединение закрыто");
                    CloseConnection();
                }
            }
            catch (Exception ex)
            {
                Log("Ошибка " + ex.Message);
            }
        }

        private void CloseConnection()
        {
            connected = false;
            try { if (reader != null) reader.Close(); } catch { }
            try { if (writer != null) writer.Close(); } catch { }
            try { if (client != null) client.Close(); } catch { }
            try { if (listener != null) listener.Stop(); } catch { }
            if (InvokeRequired)
                BeginInvoke(new Action(() => buttonStart.Enabled = true));
            else
                buttonStart.Enabled = true;
        }

        private void Log(string text)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => Log(text)));
                return;
            }
            richTextBoxLog.AppendText(text + Environment.NewLine);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            CloseConnection();
        }
    }
}