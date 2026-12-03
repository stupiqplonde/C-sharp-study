namespace WindowsFormsApp1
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
            this.labelMode = new System.Windows.Forms.Label();
            this.comboBoxMode = new System.Windows.Forms.ComboBox();
            this.labelGames = new System.Windows.Forms.Label();
            this.numericGames = new System.Windows.Forms.NumericUpDown();
            this.labelRounds = new System.Windows.Forms.Label();
            this.numericRounds = new System.Windows.Forms.NumericUpDown();
            this.labelPort = new System.Windows.Forms.Label();
            this.numericPort = new System.Windows.Forms.NumericUpDown();
            this.buttonStart = new System.Windows.Forms.Button();
            this.buttonStop = new System.Windows.Forms.Button();
            this.labelInfo = new System.Windows.Forms.Label();
            this.textBoxLog = new System.Windows.Forms.TextBox();
            this.listBoxPlayers = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.numericGames)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericRounds)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericPort)).BeginInit();
            this.SuspendLayout();
            //
            // labelMode
            //
            this.labelMode.Location = new System.Drawing.Point(12, 15);
            this.labelMode.Name = "labelMode";
            this.labelMode.Size = new System.Drawing.Size(50, 20);
            this.labelMode.Text = "Режим";
            //
            // comboBoxMode
            //
            this.comboBoxMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxMode.Location = new System.Drawing.Point(65, 11);
            this.comboBoxMode.Name = "comboBoxMode";
            this.comboBoxMode.Size = new System.Drawing.Size(210, 23);
            //
            // labelGames
            //
            this.labelGames.Location = new System.Drawing.Point(290, 15);
            this.labelGames.Name = "labelGames";
            this.labelGames.Size = new System.Drawing.Size(45, 20);
            this.labelGames.Text = "Игр";
            //
            // numericGames
            //
            this.numericGames.Location = new System.Drawing.Point(335, 11);
            this.numericGames.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numericGames.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numericGames.Name = "numericGames";
            this.numericGames.Size = new System.Drawing.Size(50, 23);
            this.numericGames.Value = new decimal(new int[] { 3, 0, 0, 0 });
            //
            // labelRounds
            //
            this.labelRounds.Location = new System.Drawing.Point(395, 15);
            this.labelRounds.Name = "labelRounds";
            this.labelRounds.Size = new System.Drawing.Size(60, 20);
            this.labelRounds.Text = "Раундов";
            //
            // numericRounds
            //
            this.numericRounds.Location = new System.Drawing.Point(460, 11);
            this.numericRounds.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.numericRounds.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numericRounds.Name = "numericRounds";
            this.numericRounds.Size = new System.Drawing.Size(50, 23);
            this.numericRounds.Value = new decimal(new int[] { 5, 0, 0, 0 });
            //
            // labelPort
            //
            this.labelPort.Location = new System.Drawing.Point(520, 15);
            this.labelPort.Name = "labelPort";
            this.labelPort.Size = new System.Drawing.Size(40, 20);
            this.labelPort.Text = "Порт";
            //
            // numericPort
            //
            this.numericPort.Location = new System.Drawing.Point(560, 11);
            this.numericPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            this.numericPort.Minimum = new decimal(new int[] { 1024, 0, 0, 0 });
            this.numericPort.Name = "numericPort";
            this.numericPort.Size = new System.Drawing.Size(75, 23);
            this.numericPort.Value = new decimal(new int[] { 8888, 0, 0, 0 });
            //
            // buttonStart
            //
            this.buttonStart.Location = new System.Drawing.Point(650, 10);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(95, 27);
            this.buttonStart.Text = "Запустить";
            this.buttonStart.UseVisualStyleBackColor = true;
            this.buttonStart.Click += new System.EventHandler(this.buttonStart_Click);
            //
            // buttonStop
            //
            this.buttonStop.Location = new System.Drawing.Point(755, 10);
            this.buttonStop.Name = "buttonStop";
            this.buttonStop.Size = new System.Drawing.Size(95, 27);
            this.buttonStop.Text = "Остановить";
            this.buttonStop.UseVisualStyleBackColor = true;
            this.buttonStop.Click += new System.EventHandler(this.buttonStop_Click);
            //
            // labelInfo
            //
            this.labelInfo.Location = new System.Drawing.Point(12, 45);
            this.labelInfo.Name = "labelInfo";
            this.labelInfo.Size = new System.Drawing.Size(838, 25);
            this.labelInfo.Text = "Сервер не запущен";
            //
            // textBoxLog
            //
            this.textBoxLog.Location = new System.Drawing.Point(12, 75);
            this.textBoxLog.Multiline = true;
            this.textBoxLog.Name = "textBoxLog";
            this.textBoxLog.ReadOnly = true;
            this.textBoxLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxLog.Size = new System.Drawing.Size(640, 470);
            //
            // listBoxPlayers
            //
            this.listBoxPlayers.FormattingEnabled = true;
            this.listBoxPlayers.Location = new System.Drawing.Point(662, 75);
            this.listBoxPlayers.Name = "listBoxPlayers";
            this.listBoxPlayers.Size = new System.Drawing.Size(188, 470);
            //
            // Form1
            //
            this.ClientSize = new System.Drawing.Size(862, 560);
            this.Controls.Add(this.labelMode);
            this.Controls.Add(this.comboBoxMode);
            this.Controls.Add(this.labelGames);
            this.Controls.Add(this.numericGames);
            this.Controls.Add(this.labelRounds);
            this.Controls.Add(this.numericRounds);
            this.Controls.Add(this.labelPort);
            this.Controls.Add(this.numericPort);
            this.Controls.Add(this.buttonStart);
            this.Controls.Add(this.buttonStop);
            this.Controls.Add(this.labelInfo);
            this.Controls.Add(this.textBoxLog);
            this.Controls.Add(this.listBoxPlayers);
            this.Name = "Form1";
            this.Text = "Камень ножницы бумага сервер";
            ((System.ComponentModel.ISupportInitialize)(this.numericGames)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericRounds)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericPort)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelMode;
        private System.Windows.Forms.ComboBox comboBoxMode;
        private System.Windows.Forms.Label labelGames;
        private System.Windows.Forms.NumericUpDown numericGames;
        private System.Windows.Forms.Label labelRounds;
        private System.Windows.Forms.NumericUpDown numericRounds;
        private System.Windows.Forms.Label labelPort;
        private System.Windows.Forms.NumericUpDown numericPort;
        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.Button buttonStop;
        private System.Windows.Forms.Label labelInfo;
        private System.Windows.Forms.TextBox textBoxLog;
        private System.Windows.Forms.ListBox listBoxPlayers;
    }
}
