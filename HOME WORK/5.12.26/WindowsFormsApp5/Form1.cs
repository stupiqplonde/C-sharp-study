using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace WindowsFormsApp5
{
    public partial class Form1 : Form
    {
        TcpClient client;
        StreamReader reader;
        StreamWriter writer;
        Thread thread;
        int slot = -1;
        int phase = 0;
        string myName = "";
        bool working = true;
        bool answerAllowed = false;

        public Form1()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            textBoxHost.Text = "127.0.0.1";
            textBoxPort.Text = "8888";
            textBoxName.Text = "Игрок";
            labelInfo.Text = "Подключитесь к серверу";
            LockMove();
            buttonConnect.Enabled = true;
        }

        void Ui(Action action)
        {
            if (InvokeRequired)
                BeginInvoke(action);
            else
                action();
        }

        void AddLog(string text)
        {
            Ui(() => textBoxLog.AppendText(text + Environment.NewLine));
        }

        void LockMove()
        {
            buttonRock.Enabled = false;
            buttonScissors.Enabled = false;
            buttonPaper.Enabled = false;
            buttonDraw.Enabled = false;
            buttonGiveUp.Enabled = false;
            buttonAccept.Enabled = false;
            buttonDecline.Enabled = false;
            buttonNext.Enabled = false;
        }

        void Send(string text)
        {
            try
            {
                if (writer != null)
                {
                    writer.WriteLine(text);
                    writer.Flush();
                }
            }
            catch (Exception ex)
            {
                AddLog("Ошибка отправки " + ex.Message);
            }
        }

        string Fig(int n)
        {
            if (n == 0) return "Камень";
            if (n == 1) return "Ножницы";
            return "Бумага";
        }

        string Result(int outcome)
        {
            if (outcome == 0) return "ничья";
            if (slot == 0)
            {
                if (outcome == 1) return "победа";
                return "поражение";
            }
            if (outcome == 1) return "поражение";
            return "победа";
        }

        string ModeName(int mode)
        {
            if (mode == 0) return "человек человек";
            if (mode == 1) return "человек компьютер";
            return "компьютер компьютер";
        }

        void Read()
        {
            try
            {
                while (working)
                {
                    string line = reader.ReadLine();
                    if (line == null) break;
                    string[] p = line.Split('|');
                    if (p.Length == 0) continue;

                    if (p[0] == "HELLO")
                    {
                        slot = int.Parse(p[1]);
                        Ui(() =>
                        {
                            labelMode.Text = "Режим " + ModeName(int.Parse(p[2]));
                            labelGame.Text = "Матч " + p[5] + " игр по " + p[6] + " раундов";
                            labelInfo.Text = "Вы " + (slot == 0 ? p[3] : slot == 1 ? p[4] : "наблюдатель");
                        });
                        AddLog("Подключение установлено");
                    }
                    else if (p[0] == "INFO")
                    {
                        phase = int.Parse(p[1]);
                        if (phase != 5) answerAllowed = false;
                        Ui(() =>
                        {
                            labelGame.Text = "Игра " + p[2] + " из " + p[3] + " раунд " + p[4] + " из " + p[5];
                            labelScore.Text = "Счёт " + p[6] + " : " + p[7] + " матч " + p[8] + " : " + p[9];
                            labelStatus.Text = p[10];
                            bool move = phase == 1 && slot >= 0;
                            buttonRock.Enabled = move;
                            buttonScissors.Enabled = move;
                            buttonPaper.Enabled = move;
                            buttonDraw.Enabled = move;
                            buttonGiveUp.Enabled = move;
                            buttonAccept.Enabled = answerAllowed;
                            buttonDecline.Enabled = answerAllowed;
                            buttonNext.Enabled = phase == 3 && slot >= 0;
                        });
                    }
                    else if (p[0] == "ROUND")
                    {
                        string text = "Раунд " + int.Parse(p[1]) + " " + Fig(int.Parse(p[2])) +
                                      " и " + Fig(int.Parse(p[3])) + " " + Result(int.Parse(p[4]));
                        Ui(() => listBoxRounds.Items.Add(text));
                        AddLog(text);
                    }
                    else if (p[0] == "GAMEOVER")
                    {
                        string text = "Игра " + p[1] + " " + p[2] + " счёт " + p[3] + " время " + p[4];
                        Ui(() =>
                        {
                            listBoxGames.Items.Add(text);
                            listBoxRounds.Items.Clear();
                        });
                        AddLog(text);
                    }
                    else if (p[0] == "MATCH")
                    {
                        Ui(() =>
                        {
                            labelScore.Text = "Итог матча " + p[1];
                            labelStatus.Text = "Самая популярная фигура " + p[2] + " самая непопулярная " + p[3];
                        });
                        AddLog("Матч завершён " + p[1]);
                    }
                    else if (p[0] == "OFFER")
                    {
                        answerAllowed = true;
                        Ui(() => labelStatus.Text = p[1] + " предлагает ничью");
                    }
                    else if (p[0] == "SYS")
                    {
                        AddLog(p[1]);
                    }
                    else if (p[0] == "CLOSE")
                    {
                        Ui(() => labelInfo.Text = "Матч завершён сервером");
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                AddLog("Ошибка чтения " + ex.Message);
            }
            working = false;
            Ui(() =>
            {
                LockMove();
                buttonConnect.Enabled = true;
            });
        }

        private void buttonConnect_Click(object sender, EventArgs e)
        {
            if (working && client != null) return;
            try
            {
                int port = int.Parse(textBoxPort.Text);
                myName = textBoxName.Text.Trim();
                if (myName.Length == 0) myName = "Игрок";
                client = new TcpClient();
                client.Connect(textBoxHost.Text.Trim(), port);
                NetworkStream stream = client.GetStream();
                reader = new StreamReader(stream, Encoding.UTF8);
                writer = new StreamWriter(stream, new UTF8Encoding(false));
                writer.AutoFlush = true;
                working = true;
                buttonConnect.Enabled = false;
                listBoxRounds.Items.Clear();
                listBoxGames.Items.Clear();
                textBoxLog.Clear();
                Send("JOIN|" + myName);
                thread = new Thread(Read);
                thread.IsBackground = true;
                thread.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Не удалось подключиться " + ex.Message, "Ошибка");
            }
        }

        private void buttonRock_Click(object sender, EventArgs e)
        {
            Send("MOVE|0");
        }

        private void buttonScissors_Click(object sender, EventArgs e)
        {
            Send("MOVE|1");
        }

        private void buttonPaper_Click(object sender, EventArgs e)
        {
            Send("MOVE|2");
        }

        private void buttonDraw_Click(object sender, EventArgs e)
        {
            Send("DRAW");
        }

        private void buttonGiveUp_Click(object sender, EventArgs e)
        {
            Send("GIVEUP");
        }

        private void buttonAccept_Click(object sender, EventArgs e)
        {
            Send("ANS|1");
        }

        private void buttonDecline_Click(object sender, EventArgs e)
        {
            Send("ANS|0");
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
            Send("NEXT");
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            working = false;
            try
            {
                if (client != null) client.Close();
            }
            catch (Exception)
            {
            }
            base.OnFormClosing(e);
        }
    }
}
