using System;
using System.Net.Sockets;
using System.Text;

class Client
{
    static void Main()
    {
        Console.Write("Введіть IP сервера: ");
        string ip = Console.ReadLine();

        Console.Write("Введіть порт: ");
        int port = int.Parse(Console.ReadLine());

        TcpClient client = new TcpClient();

        try
        {
            client.Connect(ip, port);
            Console.WriteLine("Підключено до сервера!");

            NetworkStream stream = client.GetStream();

            while (true)
            {
                Console.Write("Ви: ");
                string message = Console.ReadLine();

                byte[] data = Encoding.UTF8.GetBytes(message);
                stream.Write(data, 0, data.Length);

                if (message.Trim().ToLower() == "bye")
                {
                    Console.WriteLine("Завершення з’єднання...");
                    break;
                }

                byte[] buffer = new byte[1024];
                int bytes = stream.Read(buffer, 0, buffer.Length);

                string response = Encoding.UTF8.GetString(buffer, 0, bytes);
                Console.WriteLine("Сервер: " + response);
            }

            client.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Помилка підключення: " + ex.Message);
        }
    }
}