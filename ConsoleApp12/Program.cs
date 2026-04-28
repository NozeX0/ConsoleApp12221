using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Program
{
    private const int PORT = 3000;
    private const int BUFFER_SIZE = 1024;

    static void Main()
    {
        Socket server = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

        try
        {
            server.Bind(new IPEndPoint(IPAddress.Any, PORT));
            server.Listen(10);

            Console.WriteLine($"Server started on port {PORT}...");

            while (true)
            {
                Socket client = server.Accept();
                Console.WriteLine($"Client connected: {client.RemoteEndPoint}");

                HandleClient(client);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Server error: " + ex.Message);
        }
        finally
        {
            server.Close();
        }
    }

    static void HandleClient(Socket client)
    {
        try
        {
            byte[] buffer = new byte[BUFFER_SIZE];
            int size = client.Receive(buffer);

            if (size == 0)
                return;

            string request = Encoding.UTF8.GetString(buffer, 0, size)
                                         .Trim()
                                         .ToLower();

            Console.WriteLine($"Request: {request}");

            string response = request switch
            {
                "time" => DateTime.Now.ToLongTimeString(),
                "date" => DateTime.Now.ToShortDateString(),
                _ => "ERROR: Unknown command. Use 'time' or 'date'"
            };

            byte[] data = Encoding.UTF8.GetBytes(response);
            client.Send(data);

            Console.WriteLine($"Response sent: {response}");
        }
        catch (SocketException ex)
        {
            Console.WriteLine("Socket error: " + ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("General error: " + ex.Message);
        }
        finally
        {
            try
            {
                client.Shutdown(SocketShutdown.Both);
            }
            catch { }

            client.Close();
            Console.WriteLine("Connection closed\n");
        }
    }
}