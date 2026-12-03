namespace WindowsFormsApp5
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
            this.labelHost = new System.Windows.Forms.Label();
            this.textBoxHost = new System.Windows.Forms.TextBox();
            this.textBoxPort = new System.Windows.Forms.TextBox();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.buttonConnect = new System.Windows.Forms.Button();
            this.labelInfo = new System.Windows.Forms.Label();
            this.groupBoxMove = new System.Windows.Forms.GroupBox();
            this.buttonRock = new System.Windows.Forms.Button();
            this.buttonScissors = new System.Windows.Forms.Button();
            this.buttonPaper = new System.Windows.Forms.Button();
            this.buttonDraw = new System.Windows.Forms.Button();
            this.buttonGiveUp = new System.Windows.Forms.Button();
            this.buttonAccept = new System.Windows.Forms.Button();
            this.buttonDecline = new System.Windows.Forms.Button();
            this.buttonNext = new System.Windows.Forms.Button();
            this.labelMode = new System.Windows.Forms.Label();
            this.labelGame = new System.Windows.Forms.Label();
            this.labelScore = new System.Windows.Forms.Label();
            this.labelStatus = new System.Windows.Forms.Label();
            this.listBoxRounds = new System.Windows.Forms.ListBox();
            this.listBoxGames = new System.Windows.Forms.ListBox();
            this.textBoxLog = new System.Windows.Forms.TextBox();
            this.groupBoxMove.SuspendLayout();
            this.SuspendLayout();
            //
            // labelHost
            //
            this.labelHost.Location = new System.Drawing.Point(12, 15);
            this.labelHost.Name = "labelHost";
            this.labelHost.Size = new System.Drawing.Size(45, 20);
            this.labelHost.Text = "Адрес";
            //
            // textBoxHost
            //
            this.textBoxHost.Location = new System.Drawing.Point(60, 11);
            this.textBoxHost.Name = "textBoxHost";
            this.textBoxHost.Size = new System.Drawing.Size(120, 23);
            //
            // textBoxPort
            //
            this.textBoxPort.Location = new System.Drawing.Point(188, 11);
            this.textBoxPort.Name = "textBoxPort";
            this.textBoxPort.Size = new System.Drawing.Size(60, 23);
            //
            // textBoxName
            //
            this.textBoxName.Location = new System.Drawing.Point(256, 11);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(120, 23);
            //
            // buttonConnect
            //
            this.buttonConnect.Location = new System.Drawing.Point(385, 10);
            this.buttonConnect.Name = "buttonConnect";
            this.buttonConnect.Size = new System.Drawing.Size(120, 27);
            this.buttonConnect.Text = "Подключиться";
            this.buttonConnect.UseVisualStyleBackColor = true;
            this.buttonConnect.Click += new System.EventHandler(this.buttonConnect_Click);
            //
            // labelInfo
            //
            this.labelInfo.Location = new System.Drawing.Point(515, 15);
            this.labelInfo.Name = "labelInfo";
            this.labelInfo.Size = new System.Drawing.Size(290, 20);
            this.labelInfo.Text = "Подключитесь к серверу";
            //
            // groupBoxMove
            //
            this.groupBoxMove.Controls.Add(this.buttonRock);
            this.groupBoxMove.Controls.Add(this.buttonScissors);
            this.groupBoxMove.Controls.Add(this.buttonPaper);
            this.groupBoxMove.Controls.Add(this.buttonDraw);
            this.groupBoxMove.Controls.Add(this.buttonGiveUp);
            this.groupBoxMove.Controls.Add(this.buttonAccept);
            this.groupBoxMove.Controls.Add(this.buttonDecline);
            this.groupBoxMove.Location = new System.Drawing.Point(12, 48);
            this.groupBoxMove.Name = "groupBoxMove";
            this.groupBoxMove.Size = new System.Drawing.Size(400, 180);
            this.groupBoxMove.TabStop = false;
            this.groupBoxMove.Text = "Ход";
            //
            // buttonRock
            //
            this.buttonRock.Location = new System.Drawing.Point(16, 30);
            this.buttonRock.Name = "buttonRock";
            this.buttonRock.Size = new System.Drawing.Size(120, 35);
            this.buttonRock.Text = "Камень";
            this.buttonRock.UseVisualStyleBackColor = true;
            this.buttonRock.Click += new System.EventHandler(this.buttonRock_Click);
            //
            // buttonScissors
            //
            this.buttonScissors.Location = new System.Drawing.Point(142, 30);
            this.buttonScissors.Name = "buttonScissors";
            this.buttonScissors.Size = new System.Drawing.Size(120, 35);
            this.buttonScissors.Text = "Ножницы";
            this.buttonScissors.UseVisualStyleBackColor = true;
            this.buttonScissors.Click += new System.EventHandler(this.buttonScissors_Click);
            //
            // buttonPaper
            //
            this.buttonPaper.Location = new System.Drawing.Point(268, 30);
            this.buttonPaper.Name = "buttonPaper";
            this.buttonPaper.Size = new System.Drawing.Size(120, 35);
            this.buttonPaper.Text = "Бумага";
            this.buttonPaper.UseVisualStyleBackColor = true;
            this.buttonPaper.Click += new System.EventHandler(this.buttonPaper_Click);
            //
            // buttonDraw
            //
            this.buttonDraw.Location = new System.Drawing.Point(16, 78);
            this.buttonDraw.Name = "buttonDraw";
            this.buttonDraw.Size = new System.Drawing.Size(180, 30);
            this.buttonDraw.Text = "Предложить ничью";
            this.buttonDraw.UseVisualStyleBackColor = true;
            this.buttonDraw.Click += new System.EventHandler(this.buttonDraw_Click);
            //
            // buttonGiveUp
            //
            this.buttonGiveUp.Location = new System.Drawing.Point(206, 78);
            this.buttonGiveUp.Name = "buttonGiveUp";
            this.buttonGiveUp.Size = new System.Drawing.Size(180, 30);
            this.buttonGiveUp.Text = "Признать поражение";
            this.buttonGiveUp.UseVisualStyleBackColor = true;
            this.buttonGiveUp.Click += new System.EventHandler(this.buttonGiveUp_Click);
            //
            // buttonAccept
            //
            this.buttonAccept.Location = new System.Drawing.Point(16, 118);
            this.buttonAccept.Name = "buttonAccept";
            this.buttonAccept.Size = new System.Drawing.Size(180, 30);
            this.buttonAccept.Text = "Принять ничью";
            this.buttonAccept.UseVisualStyleBackColor = true;
            this.buttonAccept.Click += new System.EventHandler(this.buttonAccept_Click);
            //
            // buttonDecline
            //
            this.buttonDecline.Location = new System.Drawing.Point(206, 118);
            this.buttonDecline.Name = "buttonDecline";
            this.buttonDecline.Size = new System.Drawing.Size(180, 30);
            this.buttonDecline.Text = "Отклонить ничью";
            this.buttonDecline.UseVisualStyleBackColor = true;
            this.buttonDecline.Click += new System.EventHandler(this.buttonDecline_Click);
            //
            // buttonNext
            //
            this.buttonNext.Location = new System.Drawing.Point(12, 238);
            this.buttonNext.Name = "buttonNext";
            this.buttonNext.Size = new System.Drawing.Size(400, 32);
            this.buttonNext.Text = "Продолжить";
            this.buttonNext.UseVisualStyleBackColor = true;
            this.buttonNext.Click += new System.EventHandler(this.buttonNext_Click);
            //
            // labelMode
            //
            this.labelMode.Location = new System.Drawing.Point(425, 50);
            this.labelMode.Name = "labelMode";
            this.labelMode.Size = new System.Drawing.Size(380, 22);
            this.labelMode.Text = "Режим";
            //
            // labelGame
            //
            this.labelGame.Location = new System.Drawing.Point(425, 76);
            this.labelGame.Name = "labelGame";
            this.labelGame.Size = new System.Drawing.Size(380, 22);
            this.labelGame.Text = "Игра";
            //
            // labelScore
            //
            this.labelScore.Location = new System.Drawing.Point(425, 102);
            this.labelScore.Name = "labelScore";
            this.labelScore.Size = new System.Drawing.Size(380, 22);
            this.labelScore.Text = "Счёт";
            //
            // labelStatus
            //
            this.labelStatus.Location = new System.Drawing.Point(425, 128);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(380, 95);
            this.labelStatus.Text = "Статус";
            //
            // listBoxRounds
            //
            this.listBoxRounds.FormattingEnabled = true;
            this.listBoxRounds.Location = new System.Drawing.Point(12, 285);
            this.listBoxRounds.Name = "listBoxRounds";
            this.listBoxRounds.Size = new System.Drawing.Size(390, 230);
            //
            // listBoxGames
            //
            this.listBoxGames.FormattingEnabled = true;
            this.listBoxGames.Location = new System.Drawing.Point(412, 285);
            this.listBoxGames.Name = "listBoxGames";
            this.listBoxGames.Size = new System.Drawing.Size(395, 230);
            //
            // textBoxLog
            //
            this.textBoxLog.Location = new System.Drawing.Point(12, 525);
            this.textBoxLog.Multiline = true;
            this.textBoxLog.Name = "textBoxLog";
            this.textBoxLog.ReadOnly = true;
            this.textBoxLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxLog.Size = new System.Drawing.Size(795, 150);
            //
            // Form1
            //
            this.ClientSize = new System.Drawing.Size(820, 690);
            this.Controls.Add(this.labelHost);
            this.Controls.Add(this.textBoxHost);
            this.Controls.Add(this.textBoxPort);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.buttonConnect);
            this.Controls.Add(this.labelInfo);
            this.Controls.Add(this.groupBoxMove);
            this.Controls.Add(this.buttonNext);
            this.Controls.Add(this.labelMode);
            this.Controls.Add(this.labelGame);
            this.Controls.Add(this.labelScore);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.listBoxRounds);
            this.Controls.Add(this.listBoxGames);
            this.Controls.Add(this.textBoxLog);
            this.Name = "Form1";
            this.Text = "Камень ножницы бумага клиент";
            this.groupBoxMove.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelHost;
        private System.Windows.Forms.TextBox textBoxHost;
        private System.Windows.Forms.TextBox textBoxPort;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Button buttonConnect;
        private System.Windows.Forms.Label labelInfo;
        private System.Windows.Forms.GroupBox groupBoxMove;
        private System.Windows.Forms.Button buttonRock;
        private System.Windows.Forms.Button buttonScissors;
        private System.Windows.Forms.Button buttonPaper;
        private System.Windows.Forms.Button buttonDraw;
        private System.Windows.Forms.Button buttonGiveUp;
        private System.Windows.Forms.Button buttonAccept;
        private System.Windows.Forms.Button buttonDecline;
        private System.Windows.Forms.Button buttonNext;
        private System.Windows.Forms.Label labelMode;
        private System.Windows.Forms.Label labelGame;
        private System.Windows.Forms.Label labelScore;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.ListBox listBoxRounds;
        private System.Windows.Forms.ListBox listBoxGames;
        private System.Windows.Forms.TextBox textBoxLog;
    }
}
