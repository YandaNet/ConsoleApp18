using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class Server
{
    static string[] replies = new string[]
    {
        "Привіт!",
        "Я тебе чую.",
        "Цікаво...",
        "Розкажи ще.",
        "Зрозуміло.",
        "Ок",
        "Я комп’ютерний сервер."
    };

    static void Main()
    {
        int port = 5000;

        TcpListener server = new TcpListener(IPAddress.Any, port);
        server.Start();

        Console.WriteLine($"Сервер запущено на порту {port}...");
        Console.WriteLine("Очікування клієнта...");

        TcpClient client = server.AcceptTcpClient();
        Console.WriteLine("Клієнт підключився!");

        NetworkStream stream = client.GetStream();

        byte[] buffer = new byte[1024];

        while (true)
        {
            int bytes = stream.Read(buffer, 0, buffer.Length);
            if (bytes == 0) break;

            string message = Encoding.UTF8.GetString(buffer, 0, bytes);
            Console.WriteLine("Клієнт: " + message);

            if (message.Trim().ToLower() == "bye")
            {
                Console.WriteLine("Клієнт завершив з’єднання.");
                break;
            }

            Random rnd = new Random();
            string response = replies[rnd.Next(replies.Length)];

            byte[] data = Encoding.UTF8.GetBytes(response);
            stream.Write(data, 0, data.Length);
        }

        client.Close();
        server.Stop();

        Console.WriteLine("Сервер завершив роботу.");
    }
}