using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ConsoleApp4
{
    internal class Program
    {
        const int Port = 8080;
        static readonly string LogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "server.log");

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            var listener = new TcpListener(IPAddress.Any, Port);
            listener.Start();
            Log("Сервер запущен на порту " + Port);

            while (true)
            {
                Log("Ожидаем клиента");

                using (TcpClient client = listener.AcceptTcpClient())
                {
                    Log("Клиент подключился: " + client.Client.RemoteEndPoint);
                    HandleClient(client);
                    Log("Клиент отключился");
                }
            }
        }

        static void HandleClient(TcpClient client)
        {
            NetworkStream stream = client.GetStream();

            var reader = new StreamReader(stream, new UTF8Encoding(false));
            var writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };

            while (true)
            {
                string shiftLine = reader.ReadLine();
                if (shiftLine == null) return; 

                string text = reader.ReadLine();
                if (text == null) return;

                Log("Получено от клиента: сдвиг = " + shiftLine + "; текст = " + text);

                int shift;
                if (!int.TryParse(shiftLine, out shift))
                {
                    string error = "Ошибка: сдвиг должен быть целым числом";
                    Log("Отправлено клиенту: " + error);
                    writer.WriteLine(error);
                    continue;
                }

                string encrypted = Caesar(text, shift);
                Log("Отправлено клиенту: " + encrypted);
                writer.WriteLine(encrypted);
            }
        }

        static string Caesar(string text, int shift)
        {
            const string upperRu = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
            const string lowerRu = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
            const string upperEn = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lowerEn = "abcdefghijklmnopqrstuvwxyz";

            var result = new StringBuilder();
            foreach (char ch in text)
            {
                if (upperEn.IndexOf(ch) >= 0)
                    result.Append(ShiftChar(ch, shift, upperEn));
                else if (lowerEn.IndexOf(ch) >= 0)
                    result.Append(ShiftChar(ch, shift, lowerEn));
                else if (upperRu.IndexOf(ch) >= 0)
                    result.Append(ShiftChar(ch, shift, upperRu));
                else if (lowerRu.IndexOf(ch) >= 0)
                    result.Append(ShiftChar(ch, shift, lowerRu));
                else
                    result.Append(ch); 
            }
            return result.ToString();
        }

        static char ShiftChar(char ch, int shift, string alphabet)
        {
            int index = alphabet.IndexOf(ch); 
            int newIndex = (index + shift % alphabet.Length + alphabet.Length) % alphabet.Length;
            return alphabet[newIndex];
        }

        static void Log(string message)
        {
            string line = "[" + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + "] " + message;
            Console.WriteLine(line);
            try
            {
                File.AppendAllText(LogPath, line + Environment.NewLine, Encoding.UTF8);
            }
            catch (Exception e)
            {
                Console.WriteLine("Не удалось записать лог: " + e.Message);
            }
        }
    }
}
