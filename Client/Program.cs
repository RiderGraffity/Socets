using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Client
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var ipEndPoint = new IPEndPoint(IPAddress.Loopback, 5000);

            while (true)
            {
                Console.WriteLine(@"
1) Get date
2) Get time
Type 'exit' to quit");

                Console.Write("Enter: ");
                string message = Console.ReadLine();

                if (message.ToLower() == "exit")
                    break;

                using Socket client = new Socket(
                    ipEndPoint.AddressFamily,
                    SocketType.Stream,
                    ProtocolType.Tcp);

                await client.ConnectAsync(ipEndPoint);

                byte[] bytes = Encoding.UTF8.GetBytes(message);
                await client.SendAsync(bytes, SocketFlags.None);

                var buffer = new byte[1024];
                int received = client.Receive(buffer);

                string response = Encoding.UTF8.GetString(buffer, 0, received);
                Console.WriteLine($"Server: {response}");
                break;
            }
        }
    }
}