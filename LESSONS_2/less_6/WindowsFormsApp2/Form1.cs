using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        Thread Sender = new Thread(new ThreadStart(multicastSend));
        static AutoResetEvent sendSignal = new AutoResetEvent(false);
        static ConcurrentQueue<string> pending = new ConcurrentQueue<string>();
        static HashSet<string> blockedClients = new HashSet<string>();
        static object blockedLock = new object();

        public Form1()
        {
            InitializeComponent();
            Sender.IsBackground = true;
            Sender.Start();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (textBox2.Text.Length == 0)
            {
                textBox2.Text = "NEWS";
            }
        }

        static void multicastSend()
        {
            while (true)
            {
                string[] blocked;
                lock (blockedLock)
                {
                    blocked = new List<string>(blockedClients).ToArray();
                }
                foreach (string id in blocked)
                {
                    SendRaw("REMOVE" + id);
                }

                sendSignal.WaitOne(3000);

                //string payload;
                //while (pending.TryDequeue(out payload))
                //{
                //    SendRaw(payload);
                //}
            }
        }

        static void SendRaw(string payload)
        {
            Socket soc = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            soc.SetSocketOption(SocketOptionLevel.IP, SocketOptionName.MulticastTimeToLive, 2);
            IPAddress dest = IPAddress.Parse("224.5.5.5");
            IPEndPoint ipep = new IPEndPoint(dest, 4567);
            soc.Connect(ipep);
            soc.Send(Encoding.UTF8.GetBytes(payload));
            soc.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string text = textBox1.Text.Trim();
            if (text.Length == 0)
            {
                MessageBox.Show("Введите текст соо");
                return;
            }

            string type = checkBox1.Checked ? "EMERGENCY" : textBox2.Text.Trim().ToUpper();
            if (type.Length == 0)
            {
                type = "ALL";
            }

            pending.Enqueue(type + "|" + text);
            sendSignal.Set();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string id = textBox3.Text.Trim();
            if (id.Length == 0)
            {
                MessageBox.Show("Укажите имя клиента для удалкения");
                return;
            }

            lock (blockedLock)
            {
                blockedClients.Add(id);
            }
            sendSignal.Set();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
