using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

namespace WindowsFormsApp6
{
    public partial class Form1 : Form
    {
        private class User
        {
            public string Password = "";
            public bool Admin = false;
            public bool Deleted = false;
            public DateTime BanUntil = DateTime.MinValue;
        }

        private class Client
        {
            public TcpClient Tcp;
            public StreamReader Reader;
            public StreamWriter Writer;
            public string Login = "";
            public bool Admin = false;
            public List<string> Rooms = new List<string>();
        }

        private class Connection
        {
            public TcpClient Tcp;
            public StreamReader Reader;
            public StreamWriter Writer;
        }

        private class ChatServer
        {
            private TcpListener listener;
            private List<Client> clients = new List<Client>();
            private Dictionary<string, User> users = new Dictionary<string, User>();
            private List<string> bad = new List<string>();
            private object sync = new object();
            private bool work;
            private string[] words = { "дурак", "тупой", "идиот", "дебил", "убить", "ненавижу", "fuck", "shit", "маймун" };

            public Action<string> Log;

            public ChatServer()
            {
                users["admin"] = new User { Password = "admin123", Admin = true };
            }

            public void Start(int port)
            {
                listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
                work = true;
                Thread t = new Thread(new ThreadStart(Accept));
                t.IsBackground = true;
                t.Start();
                if (Log != null) Log("сервер запущен на порту " + port);
            }

            public void Stop()
            {
                work = false;
                try { listener.Stop(); } catch { }
                Client[] all;
                lock (sync) all = clients.ToArray();
                foreach (Client c in all)
                {
                    try { c.Tcp.Close(); } catch { }
                }
                if (Log != null) Log("сервер остановлен");
            }

            private void Accept()
            {
                while (work)
                {
                    TcpClient tcp;
                    try { tcp = listener.AcceptTcpClient(); }
                    catch { break; }

                    Client c = new Client();
                    c.Tcp = tcp;
                    NetworkStream stream = tcp.GetStream();
                    c.Reader = new StreamReader(stream, Encoding.UTF8);
                    c.Writer = new StreamWriter(stream, new UTF8Encoding(false));
                    c.Writer.AutoFlush = true;
                    c.Writer.NewLine = "\n";
                    lock (sync) clients.Add(c);
                    if (Log != null) Log("подключился клиент");

                    Thread t = new Thread(new ParameterizedThreadStart(WorkClient));
                    t.IsBackground = true;
                    t.Start(c);
                }
            }

            private void WorkClient(object obj)
            {
                Client c = (Client)obj;
                try
                {
                    string line;
                    while (work && (line = c.Reader.ReadLine()) != null)
                    {
                        Handle(c, line);
                    }
                }
                catch { }
                finally
                {
                    lock (sync) clients.Remove(c);
                    try { c.Tcp.Close(); } catch { }
                    if (c.Login != "") SendAll("SYSTEM " + c.Login + " ушёл из чата");
                    SendUsers();
                }
            }

            private void Handle(Client c, string line)
            {
                if (line.StartsWith("LOGIN "))
                {
                    DoLogin(c, line.Split(' '), false);
                    return;
                }
                if (line.StartsWith("REG "))
                {
                    DoLogin(c, line.Split(' '), true);
                    return;
                }
                if (c.Login == "") return;

                if (line.StartsWith("MSG ALL "))
                {
                    string text = Censor(line.Substring(8), c);
                    SendAll("MSG ALL " + c.Login + " " + text);
                    return;
                }
                if (line.StartsWith("MSG TO "))
                {
                    string rest = line.Substring(7);
                    int space = rest.IndexOf(' ');
                    if (space < 0) return;
                    string to = rest.Substring(0, space);
                    string text = Censor(rest.Substring(space + 1), c);
                    SendToLogin(to, "MSG TO " + c.Login + " " + text);
                    Write(c.Writer, "MSG TO " + c.Login + " " + text);
                    return;
                }
                if (line.StartsWith("MSG ROOM "))
                {
                    string rest = line.Substring(9);
                    int space = rest.IndexOf(' ');
                    if (space < 0) return;
                    string room = rest.Substring(0, space);
                    if (!c.Rooms.Contains(room))
                    {
                        Write(c.Writer, "ERR вы не в этой комнате");
                        return;
                    }
                    string text = Censor(rest.Substring(space + 1), c);
                    SendToRoom(room, "MSG ROOM " + c.Login + " " + text);
                    return;
                }
                if (line.StartsWith("CREATE "))
                {
                    string room = line.Substring(7).Trim();
                    if (room != "" && !c.Rooms.Contains(room)) c.Rooms.Add(room);
                    SendRooms();
                    return;
                }
                if (line.StartsWith("JOIN "))
                {
                    string room = line.Substring(5).Trim();
                    if (room != "" && !c.Rooms.Contains(room)) c.Rooms.Add(room);
                    SendRooms();
                    return;
                }
                if (line.StartsWith("LEAVE "))
                {
                    c.Rooms.Remove(line.Substring(6).Trim());
                    SendRooms();
                    return;
                }
                if (line == "USERS")
                {
                    SendUsers();
                    return;
                }
                if (line == "ROOMS")
                {
                    SendRooms();
                    return;
                }
                if (line == "BADS")
                {
                    SendBadTo(c);
                    return;
                }
                if (line.StartsWith("DELETE "))
                {
                    DoDelete(c, line.Split(' '));
                    return;
                }
                if (line.StartsWith("BAN "))
                {
                    DoBan(c, line.Split(' '));
                    return;
                }
                if (line.StartsWith("UNBAN "))
                {
                    DoUnban(c, line.Split(' '));
                    return;
                }
                if (line == "BYE")
                {
                    try { c.Tcp.Close(); } catch { }
                }
            }

            private void DoLogin(Client c, string[] p, bool register)
            {
                if (p.Length < 3)
                {
                    Write(c.Writer, "ERR неверные данные");
                    return;
                }
                string login = p[1];
                string pass = p[2];
                User user;
                lock (sync)
                {
                    if (register)
                    {
                        if (login.Length < 3 || pass.Length < 4)
                        {
                            Write(c.Writer, "ERR логин от 3 символов пароль от 4");
                            return;
                        }
                        if (users.ContainsKey(login))
                        {
                            Write(c.Writer, "ERR такой логин уже есть");
                            return;
                        }
                        users[login] = new User { Password = pass };
                    }
                    else
                    {
                        if (!users.TryGetValue(login, out user))
                        {
                            Write(c.Writer, "ERR нет такого логина");
                            return;
                        }
                        if (user.Deleted)
                        {
                            Write(c.Writer, "ERR вы удалены из чата");
                            return;
                        }
                        if (user.BanUntil > DateTime.Now)
                        {
                            Write(c.Writer, "ERR бан до " + user.BanUntil.ToString("HH:mm"));
                            return;
                        }
                        if (user.Password != pass)
                        {
                            Write(c.Writer, "ERR неверный пароль");
                            return;
                        }
                    }
                }
                c.Login = login;
                c.Admin = users[login].Admin;
                Write(c.Writer, "OK " + login + " " + (c.Admin ? "admin" : "user"));
                SendUsers();
                SendRooms();
                if (c.Admin) SendBadTo(c);
                SendAll("SYSTEM " + login + " вошёл в чат");
                if (Log != null) Log(login + " вошёл в чат");
            }

            private string Censor(string text, Client c)
            {
                string result = text;
                bool changed = false;
                foreach (string word in words)
                {
                    string replaced = Regex.Replace(result, word, "###", RegexOptions.IgnoreCase);
                    if (replaced != result)
                    {
                        changed = true;
                        result = replaced;
                    }
                }
                if (changed)
                {
                    string record = c.Login + " " + DateTime.Now.ToString("HH:mm:ss") + " " + text;
                    lock (sync) bad.Add(record);
                    SendToAdmins("BAD " + record);
                    if (Log != null) Log("цензура у " + c.Login);
                }
                return result;
            }

            private void DoDelete(Client admin, string[] p)
            {
                if (!admin.Admin)
                {
                    Write(admin.Writer, "ERR только админ");
                    return;
                }
                if (p.Length < 2) return;
                string login = p[1];
                lock (sync)
                {
                    if (!users.ContainsKey(login) || users[login].Admin)
                    {
                        Write(admin.Writer, "ERR нельзя удалить");
                        return;
                    }
                    users[login].Deleted = true;
                }
                Kick(login, "вас удалил админ");
                Write(admin.Writer, "OK пользователь удалён");
                SendAll("SYSTEM " + login + " удалён");
                SendUsers();
            }

            private void DoBan(Client admin, string[] p)
            {
                if (!admin.Admin)
                {
                    Write(admin.Writer, "ERR только админ");
                    return;
                }
                if (p.Length < 3) return;
                string login = p[1];
                int minutes;
                if (!int.TryParse(p[2], out minutes)) minutes = 1;
                if (minutes < 1) minutes = 1;
                lock (sync)
                {
                    if (!users.ContainsKey(login) || users[login].Admin || users[login].Deleted)
                    {
                        Write(admin.Writer, "ERR нельзя заблокировать");
                        return;
                    }
                    users[login].BanUntil = DateTime.Now.AddMinutes(minutes);
                }
                Kick(login, "вас заблокировали на " + minutes + " минут");
                Write(admin.Writer, "OK пользователь заблокирован");
                SendAll("SYSTEM " + login + " заблокирован");
                SendUsers();
            }

            private void DoUnban(Client admin, string[] p)
            {
                if (!admin.Admin)
                {
                    Write(admin.Writer, "ERR только админ");
                    return;
                }
                if (p.Length < 2) return;
                string login = p[1];
                lock (sync)
                {
                    if (!users.ContainsKey(login))
                    {
                        Write(admin.Writer, "ERR нет такого логина");
                        return;
                    }
                    users[login].BanUntil = DateTime.MinValue;
                }
                Write(admin.Writer, "OK пользователь разблокирован");
                SendAll("SYSTEM " + login + " разблокирован");
                SendUsers();
            }

            private void Kick(string login, string reason)
            {
                Client[] all;
                lock (sync) all = clients.ToArray();
                foreach (Client c in all)
                {
                    if (c.Login == login)
                    {
                        Write(c.Writer, "ERR " + reason);
                        try { c.Tcp.Close(); } catch { }
                    }
                }
            }

            private void SendUsers()
            {
                Client[] all;
                Dictionary<string, User> copy;
                lock (sync)
                {
                    all = clients.ToArray();
                    copy = new Dictionary<string, User>(users);
                }
                string line = "USERS ";
                foreach (KeyValuePair<string, User> pair in copy)
                {
                    bool online = false;
                    foreach (Client c in all)
                    {
                        if (c.Login == pair.Key)
                        {
                            online = true;
                            break;
                        }
                    }
                    string status = online ? "в сети" : "не в сети";
                    if (pair.Value.Admin) status = status + " админ";
                    if (pair.Value.Deleted) status = "удалён";
                    else if (pair.Value.BanUntil > DateTime.Now) status = "бан";
                    line = line + pair.Key + ":" + status + ";";
                }
                SendAll(line);
            }

            private void SendRooms()
            {
                Client[] all;
                lock (sync) all = clients.ToArray();
                List<string> names = new List<string>();
                foreach (Client c in all)
                {
                    foreach (string room in c.Rooms)
                    {
                        if (!names.Contains(room)) names.Add(room);
                    }
                }
                string line = "ROOMS ";
                for (int i = 0; i < names.Count; i++)
                {
                    line = line + names[i] + ",";
                }
                SendAll(line);
            }

            private void SendBadTo(Client c)
            {
                string[] records;
                lock (sync) records = bad.ToArray();
                foreach (string record in records) Write(c.Writer, "BAD " + record);
            }

            private void SendToAdmins(string line)
            {
                Client[] all;
                lock (sync) all = clients.ToArray();
                foreach (Client c in all)
                {
                    if (c.Admin) Write(c.Writer, line);
                }
            }

            private void SendToLogin(string login, string line)
            {
                Client[] all;
                lock (sync) all = clients.ToArray();
                foreach (Client c in all)
                {
                    if (c.Login == login) Write(c.Writer, line);
                }
            }

            private void SendToRoom(string room, string line)
            {
                Client[] all;
                lock (sync) all = clients.ToArray();
                foreach (Client c in all)
                {
                    if (c.Rooms.Contains(room)) Write(c.Writer, line);
                }
            }

            private void SendAll(string line)
            {
                Client[] all;
                lock (sync) all = clients.ToArray();
                foreach (Client c in all) Write(c.Writer, line);
            }

            private void Write(StreamWriter writer, string line)
            {
                try
                {
                    lock (writer)
                    {
                        writer.WriteLine(line);
                        writer.Flush();
                    }
                }
                catch { }
            }
        }

        private ChatServer server;
        private Connection connection;
        private Thread readerThread;
        private string myLogin = "";
        private bool myAdmin = false;
        private bool connected = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnStartServer_Click(object sender, EventArgs e)
        {
            if (server != null)
            {
                MessageBox.Show("сервер уже запущен");
                return;
            }
            int port;
            if (!int.TryParse(txtPort.Text, out port))
            {
                MessageBox.Show("порт должен быть числом");
                return;
            }
            server = new ChatServer();
            server.Log += ServerLog;
            server.Start(port);
            lblServerStatus.Text = "сервер работает";
            btnStartServer.Enabled = false;
            btnStopServer.Enabled = true;
        }

        private void btnStopServer_Click(object sender, EventArgs e)
        {
            if (server == null) return;
            server.Stop();
            server = null;
            lblServerStatus.Text = "сервер остановлен";
            btnStartServer.Enabled = true;
            btnStopServer.Enabled = false;
        }

        private void ServerLog(string text)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(ServerLog), text);
                return;
            }
            lbServerLog.Items.Add(DateTime.Now.ToString("HH:mm:ss") + " " + text);
            lbServerLog.SelectedIndex = lbServerLog.Items.Count - 1;
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string pass = txtPassword.Text;
            if (login == "" || pass == "")
            {
                lblLoginStatus.Text = "введите логин и пароль";
                return;
            }
            int port;
            if (!int.TryParse(txtPort.Text, out port))
            {
                lblLoginStatus.Text = "порт должен быть числом";
                return;
            }

            TcpClient tcp = new TcpClient();
            try { tcp.Connect(txtHost.Text.Trim(), port); }
            catch (Exception ex)
            {
                lblLoginStatus.Text = "не удалось подключиться " + ex.Message;
                return;
            }

            NetworkStream stream = tcp.GetStream();
            Connection con = new Connection();
            con.Tcp = tcp;
            con.Reader = new StreamReader(stream, Encoding.UTF8);
            con.Writer = new StreamWriter(stream, new UTF8Encoding(false));
            con.Writer.AutoFlush = true;
            con.Writer.NewLine = "\n";

            string command = chkRegister.Checked ? "REG " : "LOGIN ";
            con.Writer.WriteLine(command + login + " " + pass);
            string answer = con.Reader.ReadLine();
            if (answer == null || answer.StartsWith("ERR"))
            {
                lblLoginStatus.Text = answer == null ? "сервер закрыл соединение" : answer.Substring(4);
                try { tcp.Close(); } catch { }
                return;
            }

            string[] parts = answer.Split(' ');
            myLogin = parts.Length > 1 ? parts[1] : login;
            myAdmin = parts.Length > 2 && parts[2] == "admin";
            connection = con;
            connected = true;
            lblMe.Text = "вы " + myLogin;
            lblLoginStatus.Text = "подключено";

            if (myAdmin)
            {
                if (!tabControl1.TabPages.Contains(tabAdmin)) tabControl1.TabPages.Add(tabAdmin);
            }
            else
            {
                if (tabControl1.TabPages.Contains(tabAdmin)) tabControl1.TabPages.Remove(tabAdmin);
            }
            tabControl1.SelectedTab = tabChat;

            readerThread = new Thread(new ThreadStart(ReadAnswers));
            readerThread.IsBackground = true;
            readerThread.Start();
        }

        private void ReadAnswers()
        {
            try
            {
                string line;
                while (connected && connection != null && (line = connection.Reader.ReadLine()) != null)
                {
                    string text = line;
                    BeginInvoke(new Action(() => HandleLine(text)));
                }
            }
            catch { }
            finally
            {
                if (connected)
                {
                    BeginInvoke(new Action(() =>
                    {
                        connected = false;
                        lblLoginStatus.Text = "соединение потеряно";
                    }));
                }
            }
        }

        private void HandleLine(string line)
        {
            if (line.StartsWith("MSG ALL "))
            {
                AddMessage("[все] " + line.Substring(8));
                return;
            }
            if (line.StartsWith("MSG TO "))
            {
                AddMessage("[лично] " + line.Substring(7));
                return;
            }
            if (line.StartsWith("MSG ROOM "))
            {
                AddMessage("[комната] " + line.Substring(9));
                return;
            }
            if (line.StartsWith("SYSTEM "))
            {
                AddMessage("* " + line.Substring(7));
                return;
            }
            if (line.StartsWith("USERS "))
            {
                ShowUsers(line.Substring(6));
                return;
            }
            if (line.StartsWith("ROOMS "))
            {
                ShowRooms(line.Substring(6));
                return;
            }
            if (line.StartsWith("BAD "))
            {
                lbViolations.Items.Add(line.Substring(4));
                return;
            }
            if (line.StartsWith("ERR "))
            {
                MessageBox.Show(line.Substring(4));
            }
        }

        private void AddMessage(string text)
        {
            rtbChat.AppendText(text + Environment.NewLine);
            rtbChat.ScrollToCaret();
        }

        private void ShowUsers(string data)
        {
            lbUsers.Items.Clear();
            lbAdminUsers.Items.Clear();
            string[] parts = data.Split(';');
            foreach (string part in parts)
            {
                if (part == "") continue;
                string[] one = part.Split(':');
                if (one.Length < 2) continue;
                string login = one[0];
                string status = one[1];
                lbAdminUsers.Items.Add(login + " : " + status);
                if (status.StartsWith("в сети")) lbUsers.Items.Add(login);
            }
        }

        private void ShowRooms(string data)
        {
            lbRooms.Items.Clear();
            string[] parts = data.Split(',');
            foreach (string room in parts)
            {
                if (room != "") lbRooms.Items.Add(room);
            }
        }

        private void SendCommand(string command)
        {
            if (!connected || connection == null)
            {
                MessageBox.Show("нет соединения с сервером");
                return;
            }
            try { connection.Writer.WriteLine(command); }
            catch { MessageBox.Show("не удалось отправить"); }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string text = txtMessage.Text.Trim();
            if (text == "") return;
            if (cmbMode.SelectedIndex == 0)
            {
                SendCommand("MSG ALL " + text);
            }
            else
            {
                string target = txtTarget.Text.Trim();
                if (target == "")
                {
                    MessageBox.Show("укажите кому писать");
                    return;
                }
                if (cmbMode.SelectedIndex == 1) SendCommand("MSG TO " + target + " " + text);
                else SendCommand("MSG ROOM " + target + " " + text);
            }
            txtMessage.Clear();
        }

        private void lbUsers_DoubleClick(object sender, EventArgs e)
        {
            if (lbUsers.SelectedItem == null) return;
            cmbMode.SelectedIndex = 1;
            txtTarget.Text = lbUsers.SelectedItem.ToString();
            txtMessage.Focus();
        }

        private void lbRooms_DoubleClick(object sender, EventArgs e)
        {
            if (lbRooms.SelectedItem == null) return;
            cmbMode.SelectedIndex = 2;
            txtTarget.Text = lbRooms.SelectedItem.ToString();
            txtMessage.Focus();
        }

        private void btnCreateRoom_Click(object sender, EventArgs e)
        {
            string room = txtRoomName.Text.Trim();
            if (room == "")
            {
                MessageBox.Show("введите имя комнаты");
                return;
            }
            SendCommand("CREATE " + room);
            cmbMode.SelectedIndex = 2;
            txtTarget.Text = room;
        }

        private void btnJoinRoom_Click(object sender, EventArgs e)
        {
            string room = lbRooms.SelectedItem == null ? txtRoomName.Text.Trim() : lbRooms.SelectedItem.ToString();
            if (room == "")
            {
                MessageBox.Show("выберите комнату");
                return;
            }
            SendCommand("JOIN " + room);
            cmbMode.SelectedIndex = 2;
            txtTarget.Text = room;
        }

        private void btnLeaveRoom_Click(object sender, EventArgs e)
        {
            string room = lbRooms.SelectedItem == null ? txtRoomName.Text.Trim() : lbRooms.SelectedItem.ToString();
            if (room == "") return;
            SendCommand("LEAVE " + room);
        }

        private string SelectedUser()
        {
            if (lbAdminUsers.SelectedItem == null) return "";
            string value = lbAdminUsers.SelectedItem.ToString();
            return value.Split(':')[0].Trim();
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            string login = SelectedUser();
            if (login == "") return;
            SendCommand("DELETE " + login);
        }

        private void btnBanUser_Click(object sender, EventArgs e)
        {
            string login = SelectedUser();
            if (login == "") return;
            SendCommand("BAN " + login + " " + txtMinutes.Text.Trim());
        }

        private void btnUnbanUser_Click(object sender, EventArgs e)
        {
            string login = SelectedUser();
            if (login == "") return;
            SendCommand("UNBAN " + login);
        }

        private void btnRefreshAdmin_Click(object sender, EventArgs e)
        {
            SendCommand("USERS");
            SendCommand("BADS");
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (connected && connection != null)
            {
                try { connection.Writer.WriteLine("BYE"); } catch { }
                try { connection.Tcp.Close(); } catch { }
            }
            if (server != null) server.Stop();
        }
    }
}
