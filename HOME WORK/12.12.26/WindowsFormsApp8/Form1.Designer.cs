namespace WindowsFormsApp8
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
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.labelCity = new System.Windows.Forms.Label();
            this.textBoxCity = new System.Windows.Forms.TextBox();
            this.buttonWeather = new System.Windows.Forms.Button();
            this.labelToday = new System.Windows.Forms.Label();
            this.textBoxToday = new System.Windows.Forms.TextBox();
            this.labelForecast = new System.Windows.Forms.Label();
            this.textBoxForecast = new System.Windows.Forms.TextBox();
            this.labelFilm = new System.Windows.Forms.Label();
            this.textBoxFilm = new System.Windows.Forms.TextBox();
            this.buttonFilm = new System.Windows.Forms.Button();
            this.textBoxResult = new System.Windows.Forms.TextBox();
            this.labelTo = new System.Windows.Forms.Label();
            this.textBoxTo = new System.Windows.Forms.TextBox();
            this.labelSubject = new System.Windows.Forms.Label();
            this.textBoxSubject = new System.Windows.Forms.TextBox();
            this.labelBody = new System.Windows.Forms.Label();
            this.textBoxBody = new System.Windows.Forms.TextBox();
            this.labelLogin = new System.Windows.Forms.Label();
            this.textBoxLogin = new System.Windows.Forms.TextBox();
            this.labelPass = new System.Windows.Forms.Label();
            this.textBoxPass = new System.Windows.Forms.TextBox();
            this.buttonSend = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(900, 540);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.labelCity);
            this.tabPage1.Controls.Add(this.textBoxCity);
            this.tabPage1.Controls.Add(this.buttonWeather);
            this.tabPage1.Controls.Add(this.labelToday);
            this.tabPage1.Controls.Add(this.textBoxToday);
            this.tabPage1.Controls.Add(this.labelForecast);
            this.tabPage1.Controls.Add(this.textBoxForecast);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(892, 514);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Погода";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.labelFilm);
            this.tabPage2.Controls.Add(this.textBoxFilm);
            this.tabPage2.Controls.Add(this.buttonFilm);
            this.tabPage2.Controls.Add(this.textBoxResult);
            this.tabPage2.Controls.Add(this.labelTo);
            this.tabPage2.Controls.Add(this.textBoxTo);
            this.tabPage2.Controls.Add(this.labelSubject);
            this.tabPage2.Controls.Add(this.textBoxSubject);
            this.tabPage2.Controls.Add(this.labelBody);
            this.tabPage2.Controls.Add(this.textBoxBody);
            this.tabPage2.Controls.Add(this.labelLogin);
            this.tabPage2.Controls.Add(this.textBoxLogin);
            this.tabPage2.Controls.Add(this.labelPass);
            this.tabPage2.Controls.Add(this.textBoxPass);
            this.tabPage2.Controls.Add(this.buttonSend);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(892, 514);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Фильм";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // labelCity
            // 
            this.labelCity.AutoSize = true;
            this.labelCity.Location = new System.Drawing.Point(12, 16);
            this.labelCity.Name = "labelCity";
            this.labelCity.Size = new System.Drawing.Size(37, 13);
            this.labelCity.TabIndex = 0;
            this.labelCity.Text = "Город";
            // 
            // textBoxCity
            // 
            this.textBoxCity.Location = new System.Drawing.Point(12, 36);
            this.textBoxCity.Name = "textBoxCity";
            this.textBoxCity.Size = new System.Drawing.Size(220, 20);
            this.textBoxCity.TabIndex = 1;
            // 
            // buttonWeather
            // 
            this.buttonWeather.Location = new System.Drawing.Point(242, 34);
            this.buttonWeather.Name = "buttonWeather";
            this.buttonWeather.Size = new System.Drawing.Size(140, 23);
            this.buttonWeather.TabIndex = 2;
            this.buttonWeather.Text = "Показать погоду";
            this.buttonWeather.UseVisualStyleBackColor = true;
            this.buttonWeather.Click += new System.EventHandler(this.buttonWeather_Click);
            // 
            // labelToday
            // 
            this.labelToday.AutoSize = true;
            this.labelToday.Location = new System.Drawing.Point(12, 72);
            this.labelToday.Name = "labelToday";
            this.labelToday.Size = new System.Drawing.Size(107, 13);
            this.labelToday.TabIndex = 3;
            this.labelToday.Text = "Погода сегодня";
            // 
            // textBoxToday
            // 
            this.textBoxToday.Location = new System.Drawing.Point(12, 92);
            this.textBoxToday.Multiline = true;
            this.textBoxToday.Name = "textBoxToday";
            this.textBoxToday.ReadOnly = true;
            this.textBoxToday.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxToday.Size = new System.Drawing.Size(420, 130);
            this.textBoxToday.TabIndex = 4;
            // 
            // labelForecast
            // 
            this.labelForecast.AutoSize = true;
            this.labelForecast.Location = new System.Drawing.Point(12, 234);
            this.labelForecast.Name = "labelForecast";
            this.labelForecast.Size = new System.Drawing.Size(124, 13);
            this.labelForecast.TabIndex = 5;
            this.labelForecast.Text = "Прогноз на 7 дней";
            // 
            // textBoxForecast
            // 
            this.textBoxForecast.Location = new System.Drawing.Point(12, 254);
            this.textBoxForecast.Multiline = true;
            this.textBoxForecast.Name = "textBoxForecast";
            this.textBoxForecast.ReadOnly = true;
            this.textBoxForecast.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxForecast.Size = new System.Drawing.Size(420, 230);
            this.textBoxForecast.TabIndex = 6;
            // 
            // labelFilm
            // 
            this.labelFilm.AutoSize = true;
            this.labelFilm.Location = new System.Drawing.Point(12, 16);
            this.labelFilm.Name = "labelFilm";
            this.labelFilm.Size = new System.Drawing.Size(111, 13);
            this.labelFilm.TabIndex = 0;
            this.labelFilm.Text = "Название фильма";
            // 
            // textBoxFilm
            // 
            this.textBoxFilm.Location = new System.Drawing.Point(12, 36);
            this.textBoxFilm.Name = "textBoxFilm";
            this.textBoxFilm.Size = new System.Drawing.Size(250, 20);
            this.textBoxFilm.TabIndex = 1;
            // 
            // buttonFilm
            // 
            this.buttonFilm.Location = new System.Drawing.Point(270, 34);
            this.buttonFilm.Name = "buttonFilm";
            this.buttonFilm.Size = new System.Drawing.Size(100, 23);
            this.buttonFilm.TabIndex = 2;
            this.buttonFilm.Text = "Найти";
            this.buttonFilm.UseVisualStyleBackColor = true;
            this.buttonFilm.Click += new System.EventHandler(this.buttonFilm_Click);
            // 
            // textBoxResult
            // 
            this.textBoxResult.Location = new System.Drawing.Point(12, 72);
            this.textBoxResult.Multiline = true;
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.ReadOnly = true;
            this.textBoxResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxResult.Size = new System.Drawing.Size(400, 410);
            this.textBoxResult.TabIndex = 3;
            // 
            // labelTo
            // 
            this.labelTo.AutoSize = true;
            this.labelTo.Location = new System.Drawing.Point(440, 16);
            this.labelTo.Name = "labelTo";
            this.labelTo.Size = new System.Drawing.Size(31, 13);
            this.labelTo.TabIndex = 4;
            this.labelTo.Text = "Кому";
            // 
            // textBoxTo
            // 
            this.textBoxTo.Location = new System.Drawing.Point(440, 36);
            this.textBoxTo.Name = "textBoxTo";
            this.textBoxTo.Size = new System.Drawing.Size(220, 20);
            this.textBoxTo.TabIndex = 5;
            // 
            // labelSubject
            // 
            this.labelSubject.AutoSize = true;
            this.labelSubject.Location = new System.Drawing.Point(440, 66);
            this.labelSubject.Name = "labelSubject";
            this.labelSubject.Size = new System.Drawing.Size(34, 13);
            this.labelSubject.TabIndex = 6;
            this.labelSubject.Text = "Тема";
            // 
            // textBoxSubject
            // 
            this.textBoxSubject.Location = new System.Drawing.Point(440, 86);
            this.textBoxSubject.Name = "textBoxSubject";
            this.textBoxSubject.Size = new System.Drawing.Size(220, 20);
            this.textBoxSubject.TabIndex = 7;
            // 
            // labelBody
            // 
            this.labelBody.AutoSize = true;
            this.labelBody.Location = new System.Drawing.Point(440, 116);
            this.labelBody.Name = "labelBody";
            this.labelBody.Size = new System.Drawing.Size(83, 13);
            this.labelBody.TabIndex = 8;
            this.labelBody.Text = "Текст письма";
            // 
            // textBoxBody
            // 
            this.textBoxBody.Location = new System.Drawing.Point(440, 136);
            this.textBoxBody.Multiline = true;
            this.textBoxBody.Name = "textBoxBody";
            this.textBoxBody.Size = new System.Drawing.Size(220, 100);
            this.textBoxBody.TabIndex = 9;
            // 
            // labelLogin
            // 
            this.labelLogin.AutoSize = true;
            this.labelLogin.Location = new System.Drawing.Point(440, 246);
            this.labelLogin.Name = "labelLogin";
            this.labelLogin.Size = new System.Drawing.Size(129, 13);
            this.labelLogin.TabIndex = 10;
            this.labelLogin.Text = "Почта отправителя";
            // 
            // textBoxLogin
            // 
            this.textBoxLogin.Location = new System.Drawing.Point(440, 266);
            this.textBoxLogin.Name = "textBoxLogin";
            this.textBoxLogin.Size = new System.Drawing.Size(220, 20);
            this.textBoxLogin.TabIndex = 11;
            // 
            // labelPass
            // 
            this.labelPass.AutoSize = true;
            this.labelPass.Location = new System.Drawing.Point(440, 296);
            this.labelPass.Name = "labelPass";
            this.labelPass.Size = new System.Drawing.Size(122, 13);
            this.labelPass.TabIndex = 12;
            this.labelPass.Text = "Пароль приложения";
            // 
            // textBoxPass
            // 
            this.textBoxPass.Location = new System.Drawing.Point(440, 316);
            this.textBoxPass.Name = "textBoxPass";
            this.textBoxPass.PasswordChar = '*';
            this.textBoxPass.Size = new System.Drawing.Size(220, 20);
            this.textBoxPass.TabIndex = 13;
            // 
            // buttonSend
            // 
            this.buttonSend.Location = new System.Drawing.Point(440, 350);
            this.buttonSend.Name = "buttonSend";
            this.buttonSend.Size = new System.Drawing.Size(160, 25);
            this.buttonSend.TabIndex = 14;
            this.buttonSend.Text = "Отправить письмо";
            this.buttonSend.UseVisualStyleBackColor = true;
            this.buttonSend.Click += new System.EventHandler(this.buttonSend_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 540);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label labelCity;
        private System.Windows.Forms.TextBox textBoxCity;
        private System.Windows.Forms.Button buttonWeather;
        private System.Windows.Forms.Label labelToday;
        private System.Windows.Forms.TextBox textBoxToday;
        private System.Windows.Forms.Label labelForecast;
        private System.Windows.Forms.TextBox textBoxForecast;
        private System.Windows.Forms.Label labelFilm;
        private System.Windows.Forms.TextBox textBoxFilm;
        private System.Windows.Forms.Button buttonFilm;
        private System.Windows.Forms.TextBox textBoxResult;
        private System.Windows.Forms.Label labelTo;
        private System.Windows.Forms.TextBox textBoxTo;
        private System.Windows.Forms.Label labelSubject;
        private System.Windows.Forms.TextBox textBoxSubject;
        private System.Windows.Forms.Label labelBody;
        private System.Windows.Forms.TextBox textBoxBody;
        private System.Windows.Forms.Label labelLogin;
        private System.Windows.Forms.TextBox textBoxLogin;
        private System.Windows.Forms.Label labelPass;
        private System.Windows.Forms.TextBox textBoxPass;
        private System.Windows.Forms.Button buttonSend;
    }
}
