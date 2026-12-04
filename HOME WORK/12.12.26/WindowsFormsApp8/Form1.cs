using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WindowsFormsApp8
{
    public partial class Form1 : Form
    {
        const string WeatherKey = "31b21179c939b37e25af968fbf080994";
        const string FilmKey = "thewdb";

        string lastFilm = "";

        public Form1()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            InitializeComponent();
            this.Text = "Погода и фильмы";
            textBoxCity.Text = "Москва";
            textBoxFilm.Text = "Matrix";
        }

        string GetJson(string url)
        {
            try
            {
                using (WebClient web = new WebClient())
                {
                    web.Encoding = Encoding.UTF8;
                    return web.DownloadString(url);
                }
            }
            catch (WebException ex)
            {
                if (ex.Response != null)
                {
                    using (StreamReader reader = new StreamReader(ex.Response.GetResponseStream(), Encoding.UTF8))
                        return reader.ReadToEnd();
                }
                return "";
            }
            catch
            {
                return "";
            }
        }

        string Find(string json, string pattern)
        {
            Match match = Regex.Match(json, pattern);
            if (!match.Success) return "";
            return Regex.Unescape(match.Groups[1].Value);
        }

        string Field(string json, string name)
        {
            string value = Find(json, "\"" + name + "\"\\s*:\\s*\"([^\"]*)\"");
            if (value == "") return "-";
            return value;
        }

        private void buttonWeather_Click(object sender, EventArgs e)
        {
            string city = textBoxCity.Text.Trim();
            if (city == "")
            {
                textBoxToday.Text = "Введите город";
                textBoxForecast.Text = "";
                return;
            }

            string url = "https://api.openweathermap.org/data/2.5/weather?q=" + Uri.EscapeDataString(city)
                + "&appid=" + WeatherKey + "&units=metric&lang=ru";
            string json = GetJson(url);

            if (json == "")
            {
                textBoxToday.Text = "Не удалось получить данные с сайта";
                return;
            }

            string name = Find(json, "\"name\"\\s*:\\s*\"([^\"]*)\"");
            if (name == "")
            {
                string message = Find(json, "\"message\"\\s*:\\s*\"([^\"]*)\"");
                if (message == "") message = "Проверьте ключ и название города";
                textBoxToday.Text = message;
                textBoxForecast.Text = "";
                return;
            }

            string temp = Find(json, "\"temp\"\\s*:\\s*([-\\d.]+)");
            string description = Find(json, "\"description\"\\s*:\\s*\"([^\"]*)\"");
            string humidity = Find(json, "\"humidity\"\\s*:\\s*(\\d+)");
            string wind = Find(json, "\"speed\"\\s*:\\s*([-\\d.]+)");
            string country = Find(json, "\"country\"\\s*:\\s*\"([^\"]*)\"");

            textBoxToday.Text = name + ", " + country + Environment.NewLine
                + "Температура: " + temp + " C" + Environment.NewLine
                + "Погода: " + description + Environment.NewLine
                + "Влажность: " + humidity + "%" + Environment.NewLine
                + "Ветер: " + wind + " м/с";

            ShowForecast(city);
        }

        void ShowForecast(string city)
        {
            string url = "https://api.openweathermap.org/data/2.5/forecast/daily?q=" + Uri.EscapeDataString(city)
                + "&appid=" + WeatherKey + "&units=metric&lang=ru&cnt=7";
            string json = GetJson(url);

            if (json == "")
            {
                textBoxForecast.Text = "Прогноз недоступен";
                return;
            }

            string pattern = "\"dt\"\\s*:\\s*(\\d+)\\s*,\\s*\"temp\"\\s*:\\s*\\{([^}]*)\\}" +
                             ".*?\"description\"\\s*:\\s*\"([^\"]*)\"";
            string result = "";

            foreach (Match m in Regex.Matches(json, pattern, RegexOptions.Singleline))
            {
                string date = DateTimeOffset.FromUnixTimeSeconds(long.Parse(m.Groups[1].Value))
                    .LocalDateTime.ToString("dd.MM");
                string day = Find(m.Groups[2].Value, "\"day\"\\s*:\\s*([-\\d.]+)");
                string min = Find(m.Groups[2].Value, "\"min\"\\s*:\\s*([-\\d.]+)");
                string max = Find(m.Groups[2].Value, "\"max\"\\s*:\\s*([-\\d.]+)");
                string description = Regex.Unescape(m.Groups[3].Value);

                result += date + "  " + description + "  " + day + " C  от " + min + " до " + max
                    + Environment.NewLine;
            }

            if (result == "") result = Find(json, "\"message\"\\s*:\\s*\"([^\"]*)\"");
            if (result == "") result = "Прогноз не найден";
            textBoxForecast.Text = result;
        }

        private void buttonFilm_Click(object sender, EventArgs e)
        {
            string title = textBoxFilm.Text.Trim();
            if (title == "")
            {
                textBoxResult.Text = "Введите название фильма";
                return;
            }

            string url = "https://www.omdbapi.com/?t=" + Uri.EscapeDataString(title)
                + "&apikey=" + FilmKey + "&plot=short&r=json";
            string json = GetJson(url);

            if (json == "")
            {
                textBoxResult.Text = "Не удалось получить ответ от сайта";
                return;
            }

            string response = Find(json, "\"Response\"\\s*:\\s*\"([^\"]*)\"");
            if (response == "False")
            {
                string error = Find(json, "\"Error\"\\s*:\\s*\"([^\"]*)\"");
                textBoxResult.Text = error;
                return;
            }

            lastFilm = "Название: " + Field(json, "Title") + Environment.NewLine
                + "Год: " + Field(json, "Year") + Environment.NewLine
                + "Страна: " + Field(json, "Country") + Environment.NewLine
                + "Жанр: " + Field(json, "Genre") + Environment.NewLine
                + "Режиссёр: " + Field(json, "Director") + Environment.NewLine
                + "Актёры: " + Field(json, "Actors") + Environment.NewLine
                + "Длительность: " + Field(json, "Runtime") + Environment.NewLine
                + "Рейтинг: " + Field(json, "imdbRating") + Environment.NewLine
                + "Сюжет: " + Field(json, "Plot");

            textBoxResult.Text = lastFilm;
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            if (lastFilm == "")
            {
                MessageBox.Show("Сначала найдите фильм");
                return;
            }

            string file = Path.Combine(Path.GetTempPath(), "film.txt");

            try
            {
                File.WriteAllText(file, lastFilm, Encoding.UTF8);

                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(textBoxLogin.Text);
                    mail.To.Add(textBoxTo.Text);
                    mail.Subject = textBoxSubject.Text;
                    mail.Body = textBoxBody.Text;
                    mail.Attachments.Add(new Attachment(file));

                    SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                    smtp.EnableSsl = true;
                    smtp.Credentials = new NetworkCredential(textBoxLogin.Text, textBoxPass.Text);
                    smtp.Send(mail);
                }

                MessageBox.Show("Письмо отправлено");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
            finally
            {
                if (File.Exists(file)) File.Delete(file);
            }
        }
    }
}
