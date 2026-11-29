using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ConsoleApp1
{
    internal class Program
    {
        const int Port = 8080;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            var client = new TcpClient();
            try
            {
                client.Connect(IPAddress.Loopback, Port); 
                Console.WriteLine("Подключено к серверу " + IPAddress.Loopback + ":" + Port);

                NetworkStream stream = client.GetStream();
                var reader = new StreamReader(stream, new UTF8Encoding(false));
                var writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };

                while (true)
                {
                    Console.Write("Введите текст (или 'exit' для выхода): ");
                    string text = Console.ReadLine();
                    if (text == "exit") break;

                    Console.Write("Введите сдвиг (целое число, например 3): ");
                    string shift = Console.ReadLine();

                    writer.WriteLine(shift);
                    writer.WriteLine(text);

                    string answer = reader.ReadLine();
                    if (answer == null)
                    {
                        Console.WriteLine("Сервер закрыл соединение");
                        break;
                    }

                    Console.WriteLine("Зашифрованный текст: " + answer);
                }
            }
            catch (SocketException e)
            {
                Console.WriteLine("Ошибка подключения: " + e.Message);
            }
            finally
            {
                client.Close();
            }
        }
    }
}
