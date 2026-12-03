using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WindowsFormsApp9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string query = textBox1.Text.Trim();

            if (query.Length == 0)
            {
                MessageBox.Show("Введите текст для поиска");
                return;
            }

            textBox2.Clear();
            Cursor = Cursors.WaitCursor;
            FindInBing(query);
            Cursor = Cursors.Default;
        }

        void FindInBing(string query)
        {
            string page = Download("https://www.bing.com/search?q=" + Uri.EscapeDataString(query) + "&setlang=ru");

            if (page.Length == 0)
            {
                AddLine("Bing: не удалось получить страницу");
                return;
            }

            MatchCollection links = Regex.Matches(page,
                @"<li class=""b_algo""[\s\S]*?<h2[^>]*>[\s\S]*?<a[^>]*href=""([^""]+)""[^>]*>([\s\S]*?)</a>");

            AddLine("Bing");

            if (links.Count == 0)
            {
                AddLine("Ничего не найдено");
                AddLine("");
                return;
            }

            int found = 0;

            foreach (Match link in links)
            {
                if (found == 10)
                    break;

                string url = NormalBingLink(WebUtility.HtmlDecode(link.Groups[1].Value));
                string name = WebUtility.HtmlDecode(Regex.Replace(link.Groups[2].Value, "<[^>]+>", ""));
                AddLine(name + " - " + url);
                found++;
            }

            AddLine("");
        }

        string NormalBingLink(string url)
        {
            Match code = Regex.Match(url, "[?&]u=a1([^&]+)");

            if (code.Success)
            {
                try
                {
                    string base64 = code.Groups[1].Value;

                    while (base64.Length % 4 != 0)
                        base64 += "=";

                    return Encoding.UTF8.GetString(Convert.FromBase64String(base64));
                }
                catch
                {
                }
            }

            return url;
        }

        void AddLine(string text)
        {
            textBox2.AppendText(text + Environment.NewLine);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string query = textBox3.Text.Trim();

            if (query.Length == 0)
            {
                MessageBox.Show("Введите текст для поиска изображений");
                return;
            }

            flowLayoutPanel1.Controls.Clear();
            label4.Text = "Ищем картинки";
            Cursor = Cursors.WaitCursor;
            AddPictures(BingPictures(query));
            Cursor = Cursors.Default;
            label4.Text = "Найдено картинок: " + flowLayoutPanel1.Controls.Count;
        }

        List<string> BingPictures(string query)
        {
            List<string> urls = new List<string>();
            string page = Download("https://www.bing.com/images/search?q=" + Uri.EscapeDataString(query));
            MatchCollection links = Regex.Matches(page, @"murl&quot;:&quot;(.+?)&quot;");

            foreach (Match link in links)
            {
                if (urls.Count == 12)
                    break;

                string url = WebUtility.HtmlDecode(link.Groups[1].Value);

                if (!urls.Contains(url))
                    urls.Add(url);
            }

            return urls;
        }

        void AddPictures(List<string> urls)
        {
            foreach (string url in urls)
            {
                PictureBox box = new PictureBox();
                box.Size = new Size(180, 140);
                box.SizeMode = PictureBoxSizeMode.Zoom;
                box.ImageLocation = url;
                flowLayoutPanel1.Controls.Add(box);
            }
        }

        string Download(string url)
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
                request.Headers["Accept-Language"] = "en-US,en;q=0.9";
                request.Timeout = 20000;
                request.ReadWriteTimeout = 20000;

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream stream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    return reader.ReadToEnd();
                }
            }
            catch
            {
                return "";
            }
        }
    }
}
