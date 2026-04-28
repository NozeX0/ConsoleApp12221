using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Program
{
    private const string SERVER_IP = "127.0.0.1";
    private const int PORT = 3000;
    private const int BUFFER_SIZE = 1024;

    static void Main()
    {
        Console.WriteLine("Choose request:");
        Console.WriteLine("1 - Time");
        Console.WriteLine("2 - Date");

        string request = GetUserRequest();
        if (request == null)
            return;

        Socket client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

        try
        {
            client.Connect(new IPEndPoint(IPAddress.Parse(SERVER_IP), PORT));
            Console.WriteLine("Connected to server");

            byte[] data = Encoding.UTF8.GetBytes(request);
            client.Send(data);

            byte[] buffer = new byte[BUFFER_SIZE];
            int size = client.Receive(buffer);

            if (size > 0)
            {
                string response = Encoding.UTF8.GetString(buffer, 0, size);
                Console.WriteLine("Server response: " + response);
            }
            else
            {
                Console.WriteLine("Empty response from server");
            }
        }
        catch (SocketException ex)
        {
            Console.WriteLine("Connection error: " + ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            try
            {
                client.Shutdown(SocketShutdown.Both);
            }
            catch { }

            client.Close();
            Console.WriteLine("Connection closed");
        }
    }

    static string GetUserRequest()
    {
        string choice = Console.ReadLine();

        if (choice == "1")
            return "time";
        else if (choice == "2")
            return "date";
        else
        {
            Console.WriteLine("Invalid choice");
            return null;
        }
    }
}