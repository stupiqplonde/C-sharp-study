namespace WindowsFormsApp6
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabServer = new System.Windows.Forms.TabPage();
            this.btnStartServer = new System.Windows.Forms.Button();
            this.btnStopServer = new System.Windows.Forms.Button();
            this.lblServerStatus = new System.Windows.Forms.Label();
            this.lbServerLog = new System.Windows.Forms.ListBox();
            this.tabLogin = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkRegister = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtHost = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.lblLoginStatus = new System.Windows.Forms.Label();
            this.tabChat = new System.Windows.Forms.TabPage();
            this.rtbChat = new System.Windows.Forms.RichTextBox();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.cmbMode = new System.Windows.Forms.ComboBox();
            this.txtTarget = new System.Windows.Forms.TextBox();
            this.lbUsers = new System.Windows.Forms.ListBox();
            this.lbRooms = new System.Windows.Forms.ListBox();
            this.txtRoomName = new System.Windows.Forms.TextBox();
            this.btnCreateRoom = new System.Windows.Forms.Button();
            this.btnJoinRoom = new System.Windows.Forms.Button();
            this.btnLeaveRoom = new System.Windows.Forms.Button();
            this.lblMe = new System.Windows.Forms.Label();
            this.tabAdmin = new System.Windows.Forms.TabPage();
            this.label5 = new System.Windows.Forms.Label();
            this.lbAdminUsers = new System.Windows.Forms.ListBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtMinutes = new System.Windows.Forms.TextBox();
            this.btnDeleteUser = new System.Windows.Forms.Button();
            this.btnBanUser = new System.Windows.Forms.Button();
            this.btnUnbanUser = new System.Windows.Forms.Button();
            this.btnRefreshAdmin = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.lbViolations = new System.Windows.Forms.ListBox();
            this.tabControl1.SuspendLayout();
            this.tabServer.SuspendLayout();
            this.tabLogin.SuspendLayout();
            this.tabChat.SuspendLayout();
            this.tabAdmin.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabServer);
            this.tabControl1.Controls.Add(this.tabLogin);
            this.tabControl1.Controls.Add(this.tabChat);
            this.tabControl1.Controls.Add(this.tabAdmin);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(900, 600);
            this.tabControl1.TabIndex = 0;
            // 
            // tabServer
            // 
            this.tabServer.Controls.Add(this.btnStartServer);
            this.tabServer.Controls.Add(this.btnStopServer);
            this.tabServer.Controls.Add(this.lblServerStatus);
            this.tabServer.Controls.Add(this.lbServerLog);
            this.tabServer.Location = new System.Drawing.Point(4, 22);
            this.tabServer.Name = "tabServer";
            this.tabServer.Padding = new System.Windows.Forms.Padding(3);
            this.tabServer.Size = new System.Drawing.Size(892, 574);
            this.tabServer.TabIndex = 0;
            this.tabServer.Text = "Сервер";
            this.tabServer.UseVisualStyleBackColor = true;
            // 
            // btnStartServer
            // 
            this.btnStartServer.Location = new System.Drawing.Point(20, 20);
            this.btnStartServer.Name = "btnStartServer";
            this.btnStartServer.Size = new System.Drawing.Size(160, 32);
            this.btnStartServer.TabIndex = 0;
            this.btnStartServer.Text = "Запустить сервер";
            this.btnStartServer.UseVisualStyleBackColor = true;
            this.btnStartServer.Click += new System.EventHandler(this.btnStartServer_Click);
            // 
            // btnStopServer
            // 
            this.btnStopServer.Location = new System.Drawing.Point(186, 20);
            this.btnStopServer.Name = "btnStopServer";
            this.btnStopServer.Size = new System.Drawing.Size(160, 32);
            this.btnStopServer.TabIndex = 1;
            this.btnStopServer.Text = "Остановить сервер";
            this.btnStopServer.UseVisualStyleBackColor = true;
            this.btnStopServer.Click += new System.EventHandler(this.btnStopServer_Click);
            // 
            // lblServerStatus
            // 
            this.lblServerStatus.AutoSize = true;
            this.lblServerStatus.Location = new System.Drawing.Point(370, 28);
            this.lblServerStatus.Name = "lblServerStatus";
            this.lblServerStatus.Size = new System.Drawing.Size(105, 13);
            this.lblServerStatus.TabIndex = 2;
            this.lblServerStatus.Text = "сервер не запущен";
            // 
            // lbServerLog
            // 
            this.lbServerLog.FormattingEnabled = true;
            this.lbServerLog.Location = new System.Drawing.Point(20, 58);
            this.lbServerLog.Name = "lbServerLog";
            this.lbServerLog.Size = new System.Drawing.Size(850, 472);
            this.lbServerLog.TabIndex = 3;
            // 
            // tabLogin
            // 
            this.tabLogin.Controls.Add(this.label1);
            this.tabLogin.Controls.Add(this.txtLogin);
            this.tabLogin.Controls.Add(this.label2);
            this.tabLogin.Controls.Add(this.txtPassword);
            this.tabLogin.Controls.Add(this.chkRegister);
            this.tabLogin.Controls.Add(this.label3);
            this.tabLogin.Controls.Add(this.txtHost);
            this.tabLogin.Controls.Add(this.label4);
            this.tabLogin.Controls.Add(this.txtPort);
            this.tabLogin.Controls.Add(this.btnConnect);
            this.tabLogin.Controls.Add(this.lblLoginStatus);
            this.tabLogin.Location = new System.Drawing.Point(4, 22);
            this.tabLogin.Name = "tabLogin";
            this.tabLogin.Padding = new System.Windows.Forms.Padding(3);
            this.tabLogin.Size = new System.Drawing.Size(892, 574);
            this.tabLogin.TabIndex = 1;
            this.tabLogin.Text = "Вход";
            this.tabLogin.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(52, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Логин";
            // 
            // txtLogin
            // 
            this.txtLogin.Location = new System.Drawing.Point(120, 32);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(220, 20);
            this.txtLogin.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(45, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Пароль";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(120, 67);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(220, 20);
            this.txtPassword.TabIndex = 3;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // chkRegister
            // 
            this.chkRegister.AutoSize = true;
            this.chkRegister.Location = new System.Drawing.Point(120, 105);
            this.chkRegister.Name = "chkRegister";
            this.chkRegister.Size = new System.Drawing.Size(132, 17);
            this.chkRegister.TabIndex = 4;
            this.chkRegister.Text = "Зарегистрироваться";
            this.chkRegister.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(52, 150);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Сервер";
            // 
            // txtHost
            // 
            this.txtHost.Location = new System.Drawing.Point(120, 145);
            this.txtHost.Name = "txtHost";
            this.txtHost.Size = new System.Drawing.Size(220, 20);
            this.txtHost.TabIndex = 6;
            this.txtHost.Text = "127.0.0.1";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(360, 150);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(32, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Порт";
            // 
            // txtPort
            // 
            this.txtPort.Location = new System.Drawing.Point(405, 145);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(90, 20);
            this.txtPort.TabIndex = 8;
            this.txtPort.Text = "8888";
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(120, 171);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(220, 36);
            this.btnConnect.TabIndex = 9;
            this.btnConnect.Text = "Подключиться";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // lblLoginStatus
            // 
            this.lblLoginStatus.AutoSize = true;
            this.lblLoginStatus.Location = new System.Drawing.Point(31, 244);
            this.lblLoginStatus.Name = "lblLoginStatus";
            this.lblLoginStatus.Size = new System.Drawing.Size(221, 13);
            this.lblLoginStatus.TabIndex = 10;
            this.lblLoginStatus.Text = "администратор admin с паролем admin123";
            // 
            // tabChat
            // 
            this.tabChat.Controls.Add(this.rtbChat);
            this.tabChat.Controls.Add(this.txtMessage);
            this.tabChat.Controls.Add(this.btnSend);
            this.tabChat.Controls.Add(this.cmbMode);
            this.tabChat.Controls.Add(this.txtTarget);
            this.tabChat.Controls.Add(this.lbUsers);
            this.tabChat.Controls.Add(this.lbRooms);
            this.tabChat.Controls.Add(this.txtRoomName);
            this.tabChat.Controls.Add(this.btnCreateRoom);
            this.tabChat.Controls.Add(this.btnJoinRoom);
            this.tabChat.Controls.Add(this.btnLeaveRoom);
            this.tabChat.Controls.Add(this.lblMe);
            this.tabChat.Location = new System.Drawing.Point(4, 22);
            this.tabChat.Name = "tabChat";
            this.tabChat.Padding = new System.Windows.Forms.Padding(3);
            this.tabChat.Size = new System.Drawing.Size(892, 574);
            this.tabChat.TabIndex = 2;
            this.tabChat.Text = "Чат";
            this.tabChat.UseVisualStyleBackColor = true;
            // 
            // rtbChat
            // 
            this.rtbChat.Location = new System.Drawing.Point(15, 15);
            this.rtbChat.Name = "rtbChat";
            this.rtbChat.ReadOnly = true;
            this.rtbChat.Size = new System.Drawing.Size(600, 470);
            this.rtbChat.TabIndex = 0;
            this.rtbChat.Text = "";
            // 
            // txtMessage
            // 
            this.txtMessage.Location = new System.Drawing.Point(15, 500);
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.Size = new System.Drawing.Size(480, 20);
            this.txtMessage.TabIndex = 1;
            // 
            // btnSend
            // 
            this.btnSend.Location = new System.Drawing.Point(505, 500);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(110, 30);
            this.btnSend.TabIndex = 2;
            this.btnSend.Text = "Отправить";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // cmbMode
            // 
            this.cmbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMode.Items.AddRange(new object[] {
            "Все",
            "Лично",
            "Комната"});
            this.cmbMode.Location = new System.Drawing.Point(30, 540);
            this.cmbMode.Name = "cmbMode";
            this.cmbMode.Size = new System.Drawing.Size(150, 21);
            this.cmbMode.TabIndex = 3;
            // 
            // txtTarget
            // 
            this.txtTarget.Location = new System.Drawing.Point(186, 540);
            this.txtTarget.Name = "txtTarget";
            this.txtTarget.Size = new System.Drawing.Size(150, 20);
            this.txtTarget.TabIndex = 4;
            // 
            // lbUsers
            // 
            this.lbUsers.FormattingEnabled = true;
            this.lbUsers.Location = new System.Drawing.Point(630, 15);
            this.lbUsers.Name = "lbUsers";
            this.lbUsers.Size = new System.Drawing.Size(240, 212);
            this.lbUsers.TabIndex = 5;
            this.lbUsers.DoubleClick += new System.EventHandler(this.lbUsers_DoubleClick);
            // 
            // lbRooms
            // 
            this.lbRooms.FormattingEnabled = true;
            this.lbRooms.Location = new System.Drawing.Point(630, 233);
            this.lbRooms.Name = "lbRooms";
            this.lbRooms.Size = new System.Drawing.Size(240, 147);
            this.lbRooms.TabIndex = 6;
            this.lbRooms.DoubleClick += new System.EventHandler(this.lbRooms_DoubleClick);
            // 
            // txtRoomName
            // 
            this.txtRoomName.Location = new System.Drawing.Point(630, 405);
            this.txtRoomName.Name = "txtRoomName";
            this.txtRoomName.Size = new System.Drawing.Size(150, 20);
            this.txtRoomName.TabIndex = 7;
            // 
            // btnCreateRoom
            // 
            this.btnCreateRoom.Location = new System.Drawing.Point(786, 401);
            this.btnCreateRoom.Name = "btnCreateRoom";
            this.btnCreateRoom.Size = new System.Drawing.Size(80, 24);
            this.btnCreateRoom.TabIndex = 8;
            this.btnCreateRoom.Text = "Создать";
            this.btnCreateRoom.UseVisualStyleBackColor = true;
            this.btnCreateRoom.Click += new System.EventHandler(this.btnCreateRoom_Click);
            // 
            // btnJoinRoom
            // 
            this.btnJoinRoom.Location = new System.Drawing.Point(630, 440);
            this.btnJoinRoom.Name = "btnJoinRoom";
            this.btnJoinRoom.Size = new System.Drawing.Size(75, 24);
            this.btnJoinRoom.TabIndex = 9;
            this.btnJoinRoom.Text = "Войти";
            this.btnJoinRoom.UseVisualStyleBackColor = true;
            this.btnJoinRoom.Click += new System.EventHandler(this.btnJoinRoom_Click);
            // 
            // btnLeaveRoom
            // 
            this.btnLeaveRoom.Location = new System.Drawing.Point(746, 440);
            this.btnLeaveRoom.Name = "btnLeaveRoom";
            this.btnLeaveRoom.Size = new System.Drawing.Size(75, 24);
            this.btnLeaveRoom.TabIndex = 10;
            this.btnLeaveRoom.Text = "Выйти";
            this.btnLeaveRoom.UseVisualStyleBackColor = true;
            this.btnLeaveRoom.Click += new System.EventHandler(this.btnLeaveRoom_Click);
            // 
            // lblMe
            // 
            this.lblMe.AutoSize = true;
            this.lblMe.Location = new System.Drawing.Point(627, 467);
            this.lblMe.Name = "lblMe";
            this.lblMe.Size = new System.Drawing.Size(71, 13);
            this.lblMe.TabIndex = 11;
            this.lblMe.Text = "вы не вошли";
            // 
            // tabAdmin
            // 
            this.tabAdmin.Controls.Add(this.label5);
            this.tabAdmin.Controls.Add(this.lbAdminUsers);
            this.tabAdmin.Controls.Add(this.label6);
            this.tabAdmin.Controls.Add(this.txtMinutes);
            this.tabAdmin.Controls.Add(this.btnDeleteUser);
            this.tabAdmin.Controls.Add(this.btnBanUser);
            this.tabAdmin.Controls.Add(this.btnUnbanUser);
            this.tabAdmin.Controls.Add(this.btnRefreshAdmin);
            this.tabAdmin.Controls.Add(this.label7);
            this.tabAdmin.Controls.Add(this.lbViolations);
            this.tabAdmin.Location = new System.Drawing.Point(4, 22);
            this.tabAdmin.Name = "tabAdmin";
            this.tabAdmin.Padding = new System.Windows.Forms.Padding(3);
            this.tabAdmin.Size = new System.Drawing.Size(892, 574);
            this.tabAdmin.TabIndex = 3;
            this.tabAdmin.Text = "Админка";
            this.tabAdmin.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(163, 24);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(80, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "Пользователи";
            // 
            // lbAdminUsers
            // 
            this.lbAdminUsers.FormattingEnabled = true;
            this.lbAdminUsers.Location = new System.Drawing.Point(34, 39);
            this.lbAdminUsers.Name = "lbAdminUsers";
            this.lbAdminUsers.Size = new System.Drawing.Size(400, 303);
            this.lbAdminUsers.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(440, 42);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(59, 13);
            this.label6.TabIndex = 2;
            this.label6.Text = "Бан минут";
            // 
            // txtMinutes
            // 
            this.txtMinutes.Location = new System.Drawing.Point(540, 39);
            this.txtMinutes.Name = "txtMinutes";
            this.txtMinutes.Size = new System.Drawing.Size(80, 20);
            this.txtMinutes.TabIndex = 3;
            this.txtMinutes.Text = "10";
            // 
            // btnDeleteUser
            // 
            this.btnDeleteUser.Location = new System.Drawing.Point(443, 63);
            this.btnDeleteUser.Name = "btnDeleteUser";
            this.btnDeleteUser.Size = new System.Drawing.Size(180, 30);
            this.btnDeleteUser.TabIndex = 4;
            this.btnDeleteUser.Text = "Удалить навсегда";
            this.btnDeleteUser.UseVisualStyleBackColor = true;
            this.btnDeleteUser.Click += new System.EventHandler(this.btnDeleteUser_Click);
            // 
            // btnBanUser
            // 
            this.btnBanUser.Location = new System.Drawing.Point(440, 110);
            this.btnBanUser.Name = "btnBanUser";
            this.btnBanUser.Size = new System.Drawing.Size(180, 30);
            this.btnBanUser.TabIndex = 5;
            this.btnBanUser.Text = "Заблокировать";
            this.btnBanUser.UseVisualStyleBackColor = true;
            this.btnBanUser.Click += new System.EventHandler(this.btnBanUser_Click);
            // 
            // btnUnbanUser
            // 
            this.btnUnbanUser.Location = new System.Drawing.Point(443, 146);
            this.btnUnbanUser.Name = "btnUnbanUser";
            this.btnUnbanUser.Size = new System.Drawing.Size(180, 30);
            this.btnUnbanUser.TabIndex = 6;
            this.btnUnbanUser.Text = "Разблокировать";
            this.btnUnbanUser.UseVisualStyleBackColor = true;
            this.btnUnbanUser.Click += new System.EventHandler(this.btnUnbanUser_Click);
            // 
            // btnRefreshAdmin
            // 
            this.btnRefreshAdmin.Location = new System.Drawing.Point(440, 182);
            this.btnRefreshAdmin.Name = "btnRefreshAdmin";
            this.btnRefreshAdmin.Size = new System.Drawing.Size(180, 30);
            this.btnRefreshAdmin.TabIndex = 7;
            this.btnRefreshAdmin.Text = "Обновить списки";
            this.btnRefreshAdmin.UseVisualStyleBackColor = true;
            this.btnRefreshAdmin.Click += new System.EventHandler(this.btnRefreshAdmin_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(17, 374);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(64, 13);
            this.label7.TabIndex = 8;
            this.label7.Text = "Нарушения";
            // 
            // lbViolations
            // 
            this.lbViolations.FormattingEnabled = true;
            this.lbViolations.Location = new System.Drawing.Point(20, 390);
            this.lbViolations.Name = "lbViolations";
            this.lbViolations.Size = new System.Drawing.Size(850, 160);
            this.lbViolations.TabIndex = 9;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Чат";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.tabControl1.ResumeLayout(false);
            this.tabServer.ResumeLayout(false);
            this.tabServer.PerformLayout();
            this.tabLogin.ResumeLayout(false);
            this.tabLogin.PerformLayout();
            this.tabChat.ResumeLayout(false);
            this.tabChat.PerformLayout();
            this.tabAdmin.ResumeLayout(false);
            this.tabAdmin.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabServer;
        private System.Windows.Forms.Button btnStartServer;
        private System.Windows.Forms.Button btnStopServer;
        private System.Windows.Forms.Label lblServerStatus;
        private System.Windows.Forms.ListBox lbServerLog;
        private System.Windows.Forms.TabPage tabLogin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkRegister;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtHost;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Label lblLoginStatus;
        private System.Windows.Forms.TabPage tabChat;
        private System.Windows.Forms.RichTextBox rtbChat;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.ComboBox cmbMode;
        private System.Windows.Forms.TextBox txtTarget;
        private System.Windows.Forms.ListBox lbUsers;
        private System.Windows.Forms.ListBox lbRooms;
        private System.Windows.Forms.TextBox txtRoomName;
        private System.Windows.Forms.Button btnCreateRoom;
        private System.Windows.Forms.Button btnJoinRoom;
        private System.Windows.Forms.Button btnLeaveRoom;
        private System.Windows.Forms.Label lblMe;
        private System.Windows.Forms.TabPage tabAdmin;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ListBox lbAdminUsers;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtMinutes;
        private System.Windows.Forms.Button btnDeleteUser;
        private System.Windows.Forms.Button btnBanUser;
        private System.Windows.Forms.Button btnUnbanUser;
        private System.Windows.Forms.Button btnRefreshAdmin;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ListBox lbViolations;
    }
}
