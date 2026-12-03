using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        static TcpListener listener;
        static TcpClient[] clients = new TcpClient[2];
        static StreamWriter[] writers = new StreamWriter[2];
        static string[] names = { "Игрок 1", "Игрок 2" };
        static StreamWriter watcher;
        static int[] moves = new int[2];
        static bool[] ready = new bool[2];
        static Random rnd = new Random();
        static object lockObj = new object();
        static int mode;
        static int games;
        static int rounds;
        static int game;
        static int round;
        static int s0;
        static int s1;
        static int w0;
        static int w1;
        static int phase;
        static int offerFrom = -1;
        static int ticket;
        static int connected;
        static DateTime gameStart;
        static List<int> allFigures = new List<int>();
        static List<string> gameResults = new List<string>();

        static event Action<string> Log;

        public Form1()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            comboBoxMode.Items.Add("человек человек");
            comboBoxMode.Items.Add("человек компьютер");
            comboBoxMode.Items.Add("компьютер компьютер");
            comboBoxMode.SelectedIndex = 1;
            buttonStop.Enabled = false;
            Log += OnLog;
            AddLog("Сервер камень ножницы бумага");
        }

        static void AddLog(string text)
        {
            Action<string> h = Log;
            if (h != null) h(text);
        }

        void OnLog(string text)
        {
            if (textBoxLog.InvokeRequired)
            {
                textBoxLog.BeginInvoke(new Action<string>(OnLog), text);
                return;
            }
            textBoxLog.AppendText(text + Environment.NewLine);
        }

        void ShowInfo(string text)
        {
            if (labelInfo.InvokeRequired)
            {
                labelInfo.BeginInvoke(new Action<string>(ShowInfo), text);
                return;
            }
            labelInfo.Text = text;
        }

        void ShowPlayers()
        {
            if (listBoxPlayers.InvokeRequired)
            {
                listBoxPlayers.BeginInvoke(new Action(ShowPlayers));
                return;
            }
            listBoxPlayers.Items.Clear();
            if (clients[0] != null) listBoxPlayers.Items.Add(names[0]);
            if (clients[1] != null) listBoxPlayers.Items.Add(names[1]);
            if (watcher != null) listBoxPlayers.Items.Add("наблюдатель");
        }

        string Fig(int n)
        {
            if (n == 0) return "Камень";
            if (n == 1) return "Ножницы";
            return "Бумага";
        }

        string Status()
        {
            if (phase == 0) return "Ожидание игроков";
            if (phase == 1) return "Раунд " + round + " из " + rounds + " сделайте ход";
            if (phase == 2) return "Раунд завершён";
            if (phase == 3) return "Игра завершена нажмите продолжить";
            if (phase == 4) return "Матч завершён";
            return "Предложение ничьи";
        }

        void SendAll(string text)
        {
            if (writers[0] != null) writers[0].WriteLine(text);
            if (writers[1] != null) writers[1].WriteLine(text);
            if (watcher != null) watcher.WriteLine(text);
        }

        void SendInfo()
        {
            string text = "INFO|" + phase + "|" + game + "|" + games + "|" + round + "|" + rounds +
                          "|" + s0 + "|" + s1 + "|" + w0 + "|" + w1 + "|" + Status();
            SendAll(text);
        }

        void SendHello(int slot)
        {
            if (slot < 0)
            {
                if (watcher != null)
                    watcher.WriteLine("HELLO|-1|" + mode + "|" + names[0] + "|" + names[1] + "|" + games + "|" + rounds);
                return;
            }
            if (writers[slot] == null) return;
            writers[slot].WriteLine("HELLO|" + slot + "|" + mode + "|" + names[0] + "|" + names[1] + "|" + games + "|" + rounds);
        }

        bool IsComputer(int slot)
        {
            if (mode == 2) return true;
            if (mode == 1 && slot == 1) return true;
            return false;
        }

        void SetComputerMoves()
        {
            if (IsComputer(0) && moves[0] < 0) moves[0] = rnd.Next(3);
            if (IsComputer(1) && moves[1] < 0) moves[1] = rnd.Next(3);
        }

        string GameResult()
        {
            if (s0 == s1) return "Ничья";
            if (s0 > s1) return "Победа игрока 1";
            return "Победа игрока 2";
        }

        string TimeText()
        {
            TimeSpan t = DateTime.Now - gameStart;
            return (int)t.TotalSeconds + " сек";
        }

        void StartGame()
        {
            round = 1;
            s0 = 0;
            s1 = 0;
            moves[0] = -1;
            moves[1] = -1;
            ready[0] = false;
            ready[1] = false;
            offerFrom = -1;
            phase = 1;
            gameStart = DateTime.Now;
            AddLog("Игра " + game + " раунд 1");
            SendInfo();
            SetComputerMoves();
            if (moves[0] >= 0 && moves[1] >= 0) ResolveRound();
        }

        void ResolveRound()
        {
            int f0 = moves[0];
            int f1 = moves[1];
            int outcome;
            if (f0 == f1) outcome = 0;
            else if ((f0 == 0 && f1 == 1) || (f0 == 1 && f1 == 2) || (f0 == 2 && f1 == 0)) outcome = 1;
            else outcome = 2;

            if (outcome == 1) s0++;
            else if (outcome == 2) s1++;

            allFigures.Add(f0);
            allFigures.Add(f1);
            SendAll("ROUND|" + round + "|" + f0 + "|" + f1 + "|" + outcome);
            AddLog("Раунд " + round + " " + Fig(f0) + " и " + Fig(f1));
            phase = 2;
            SendInfo();
            ticket++;
            int current = ticket;
            Thread t = new Thread(() => NextStep(current));
            t.IsBackground = true;
            t.Start();
        }

        void NextStep(int current)
        {
            Thread.Sleep(1500);
            lock (lockObj)
            {
                if (current != ticket || phase != 2 || listener == null) return;
                round++;
                moves[0] = -1;
                moves[1] = -1;
                ready[0] = false;
                ready[1] = false;
                if (round > rounds)
                {
                    EndGame("Все раунды", GameResult());
                }
                else
                {
                    phase = 1;
                    SetComputerMoves();
                    SendInfo();
                    if (moves[0] >= 0 && moves[1] >= 0) ResolveRound();
                }
            }
        }

        void EndGame(string reason, string result)
        {
            string line = "Игра " + game + " " + result + " счёт " + s0 + ":" + s1 + " время " + TimeText();
            gameResults.Add(line);
            SendAll("GAMEOVER|" + game + "|" + result + "|" + s0 + ":" + s1 + "|" + TimeText());
            if (result == "Победа игрока 1") w0++;
            else if (result == "Победа игрока 2") w1++;
            phase = 3;
            offerFrom = -1;
            ready[0] = false;
            ready[1] = false;
            if (IsComputer(0)) ready[0] = true;
            if (IsComputer(1)) ready[1] = true;
            SendInfo();
            AddLog(line + " причина " + reason);
            CheckNext();
        }

        void CheckNext()
        {
            if (phase != 3) return;
            if (!ready[0] || !ready[1]) return;
            game++;
            if (game > games) FinishMatch();
            else StartGame();
        }

        string[] Popular()
        {
            int[] count = new int[3];
            foreach (int f in allFigures) count[f]++;
            int max = 0;
            int min = 0;
            for (int i = 1; i < 3; i++)
            {
                if (count[i] > count[max]) max = i;
                if (count[i] < count[min]) min = i;
            }
            return new string[] { Fig(max) + " " + count[max], Fig(min) + " " + count[min] };
        }

        void FinishMatch()
        {
            string result = "Ничья";
            if (w0 > w1) result = "Победа игрока 1";
            else if (w1 > w0) result = "Победа игрока 2";
            string[] popular = Popular();
            SendAll("MATCH|" + result + "|" + popular[0] + "|" + popular[1]);
            phase = 4;
            SendInfo();
            AddLog("Матч завершён " + result);
            ticket++;
            int current = ticket;
            Thread t = new Thread(() =>
            {
                Thread.Sleep(3500);
                lock (lockObj)
                {
                    if (current != ticket) return;
                    SendAll("CLOSE");
                    CloseAll();
                }
            });
            t.IsBackground = true;
            t.Start();
        }

        void CheckStart()
        {
            if (phase != 0) return;
            bool enough;
            if (mode == 0) enough = clients[0] != null && clients[1] != null;
            else if (mode == 1) enough = clients[0] != null;
            else enough = watcher != null;
            if (!enough) return;
            game = 1;
            w0 = 0;
            w1 = 0;
            allFigures.Clear();
            gameResults.Clear();
            StartGame();
        }

        void Disconnect(int slot)
        {
            if (slot < 0)
            {
                watcher = null;
                return;
            }
            connected--;
            clients[slot] = null;
            writers[slot] = null;
            AddLog(names[slot] + " отключился");
            ready[0] = true;
            ready[1] = true;
            if (phase != 4)
            {
                SendAll("SYS|Игрок отключился матч завершён");
                SendAll("CLOSE");
                phase = 4;
            }
            ShowPlayers();
        }

        void CloseAll()
        {
            for (int i = 0; i < 2; i++)
            {
                if (clients[i] != null)
                {
                    try { clients[i].Close(); } catch (Exception) { }
                    clients[i] = null;
                    writers[i] = null;
                }
            }
            watcher = null;
            ShowPlayers();
        }

        void HandleClient(TcpClient c, int slot)
        {
            using (c)
            using (NetworkStream ns = c.GetStream())
            using (StreamReader reader = new StreamReader(ns, Encoding.UTF8))
            using (StreamWriter writer = new StreamWriter(ns, new UTF8Encoding(false)))
            {
                writer.AutoFlush = true;
                lock (lockObj)
                {
                    if (slot < 0) watcher = writer;
                    else
                    {
                        clients[slot] = c;
                        writers[slot] = writer;
                    }
                    connected++;
                    SendHello(slot);
                    SendInfo();
                    ShowPlayers();
                    AddLog("Подключился " + (slot < 0 ? "наблюдатель" : names[slot]));
                    CheckStart();
                }

                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] p = line.Split('|');
                    lock (lockObj)
                    {
                        if (p[0] == "JOIN" && slot >= 0)
                        {
                            if (p.Length > 1 && p[1].Length > 0) names[slot] = p[1];
                            SendHello(slot);
                            SendHello(1 - slot);
                        }
                        else if (p[0] == "MOVE" && phase == 1 && slot >= 0 && moves[slot] < 0)
                        {
                            moves[slot] = int.Parse(p[1]);
                            AddLog(names[slot] + " выбрал " + Fig(moves[slot]));
                            SetComputerMoves();
                            if (moves[0] >= 0 && moves[1] >= 0) ResolveRound();
                        }
                        else if (p[0] == "DRAW" && phase == 1 && slot >= 0)
                        {
                            int other = 1 - slot;
                            if (IsComputer(other))
                            {
                                bool accept = (slot == 0 && s0 < s1) || (slot == 1 && s1 < s0);
                                if (accept) EndGame("ничья по предложению", "Ничья");
                                else SendAll("SYS|Компьютер отклонил ничью");
                            }
                            else
                            {
                                offerFrom = slot;
                                phase = 5;
                                if (writers[other] != null) writers[other].WriteLine("OFFER|" + names[slot]);
                                SendInfo();
                            }
                        }
                        else if (p[0] == "ANS" && phase == 5 && slot >= 0 && slot != offerFrom)
                        {
                            if (p[1] == "1") EndGame("ничья по предложению", "Ничья");
                            else
                            {
                                phase = 1;
                                offerFrom = -1;
                                SendAll("SYS|Ничья отклонена");
                                SendInfo();
                            }
                        }
                        else if (p[0] == "GIVEUP" && phase == 1 && slot >= 0)
                        {
                            int other = 1 - slot;
                            EndGame("признание поражения", "Победа игрока " + (other + 1));
                        }
                        else if (p[0] == "NEXT" && phase == 3 && slot >= 0)
                        {
                            ready[slot] = true;
                            CheckNext();
                        }
                    }
                }
                lock (lockObj) Disconnect(slot);
            }
        }

        void AcceptLoop()
        {
            try
            {
                while (listener != null)
                {
                    TcpClient c = listener.AcceptTcpClient();
                    int slot;
                    lock (lockObj)
                    {
                        if (mode == 2) slot = -1;
                        else if (clients[0] == null) slot = 0;
                        else if (clients[1] == null) slot = 1;
                        else
                        {
                            c.Close();
                            continue;
                        }
                    }
                    Thread t = new Thread(() => HandleClient(c, slot));
                    t.IsBackground = true;
                    t.Start();
                }
            }
            catch (Exception ex)
            {
                AddLog("Ошибка сервера " + ex.Message);
            }
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            if (listener != null) return;
            try
            {
                mode = comboBoxMode.SelectedIndex;
                games = (int)numericGames.Value;
                rounds = (int)numericRounds.Value;
                int port = (int)numericPort.Value;
                phase = 0;
                connected = 0;
                game = 1;
                ticket = 0;
                listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
                buttonStart.Enabled = false;
                buttonStop.Enabled = true;
                comboBoxMode.Enabled = false;
                numericGames.Enabled = false;
                numericRounds.Enabled = false;
                numericPort.Enabled = false;
                ShowInfo("Сервер запущен порт " + port);
                AddLog("Сервер запущен порт " + port);
                Thread t = new Thread(AcceptLoop);
                t.IsBackground = true;
                t.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Не удалось запустить сервер " + ex.Message, "Ошибка");
            }
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            lock (lockObj)
            {
                if (listener != null)
                {
                    listener.Stop();
                    listener = null;
                    SendAll("CLOSE");
                    CloseAll();
                    AddLog("Сервер остановлен");
                }
            }
            ticket++;
            phase = 0;
            buttonStart.Enabled = true;
            buttonStop.Enabled = false;
            comboBoxMode.Enabled = true;
            numericGames.Enabled = true;
            numericRounds.Enabled = true;
            numericPort.Enabled = true;
            ShowInfo("Сервер не запущен");
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            buttonStop_Click(this, EventArgs.Empty);
            base.OnFormClosing(e);
        }
    }
}
