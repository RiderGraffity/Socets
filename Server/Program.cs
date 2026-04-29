using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IPEndPoint ipEndPoint = new IPEndPoint(IPAddress.Any, 5000);

            using Socket listener = new Socket(
                ipEndPoint.AddressFamily,
                SocketType.Stream,
                ProtocolType.Tcp);

            listener.Bind(ipEndPoint);
            listener.Listen(100);

            Console.WriteLine("Server started...");

            using Socket handler = listener.Accept();
            Console.WriteLine("Client connected!");

            var buffer = new byte[1024];
            int received = handler.Receive(buffer);

            if (received > 0)
            {
                string message = Encoding.UTF8.GetString(buffer, 0, received);
                Console.WriteLine($"Received: {message}");

                string reply;

                if (message == "1")
                {
                    reply = DateTime.Now.ToString("dd.MM.yyyy");
                }
                else if (message == "2")
                {
                    reply = DateTime.Now.ToString("HH:mm:ss");
                }
                else
                {
                    reply = "Unknown command";
                }

                byte[] replyBytes = Encoding.UTF8.GetBytes(reply);
                handler.Send(replyBytes);
            }

            handler.Shutdown(SocketShutdown.Both);
            handler.Close();

            Console.WriteLine("Connection closed.");
        }
    }
}