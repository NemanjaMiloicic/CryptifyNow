using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CryptifyNow
{
    public static class TCP
    {
        public static bool serverRunning;
        public static bool listeningClient;
        public static bool connectedToServer;
        public static TcpClient client;
        public static TcpListener server;

        public static void StartServer(int port)
        {
            server = new TcpListener(IPAddress.Any, port);
            server.Start();
            serverRunning = true;
            MessageBox.Show($"Server started on port {port}");

            Task.Run(() =>
            {
                while (serverRunning)
                {
                    try
                    {
                        TcpClient newClient = server.AcceptTcpClient();
                        Task.Run(() => HandleClient(newClient));
                    }
                    catch (SocketException) { break; }
                }
            });
        }

        private static void HandleClient(TcpClient tcpClient)
        {
            listeningClient = true;
            string remoteAddress = tcpClient.Client.RemoteEndPoint.ToString();
            MessageBox.Show($"Client connected {remoteAddress}");

            using (NetworkStream ns = tcpClient.GetStream())
            using (BinaryReader reader = new BinaryReader(ns, Encoding.UTF8, true))
            {
                try
                {
                    while (tcpClient.Connected)
                    {
                        
                        string fileName;
                        try
                        {
                            fileName = reader.ReadString();
                        }
                        catch (EndOfStreamException)
                        {
                            break; 
                        }

                        string model = reader.ReadString();
                        string key = reader.ReadString();
                        int originalLength = reader.ReadInt32();
                        int dataLength = reader.ReadInt32();

                        byte[] data = new byte[dataLength];
                        int totalRead = 0;
                        while (totalRead < dataLength)
                        {
                            int bytesRead = ns.Read(data, totalRead, dataLength - totalRead);
                            if (bytesRead == 0)
                                throw new IOException("Connection lost.");
                            totalRead += bytesRead;
                        }

                        byte[] decryptedData;

                        if (model == "TEA")
                        {
                            decryptedData = new byte[data.Length];
                            Array.Copy(data, decryptedData, data.Length);
                            Tea.Decrypt(decryptedData, Encoding.UTF8.GetBytes(key));
                            Array.Resize(ref decryptedData, originalLength);
                        }
                        else if (model == "LEA")
                        {
                            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
                            byte[] iv = new byte[16];
                            decryptedData = LEA128.EncryptCTR(keyBytes, iv, data);
                            Array.Resize(ref decryptedData, originalLength);
                        }
                        else
                        {
                            throw new Exception("Unknown encryption model: " + model);
                        }

                        string savePath = Path.Combine(Settings.XFolderPath, $"received_{fileName}");
                        File.WriteAllBytes(savePath, decryptedData);

                        MessageBox.Show($"File received and decrypted from {remoteAddress}.\nSaved as {savePath}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error handling client: {ex.Message}");
                }
            }

            tcpClient.Close();
            listeningClient = false;
        }

        public static void StopServer()
        {
            if (serverRunning)
            {
                if (listeningClient)
                {
                    client?.Close();
                    listeningClient = false;
                }
                server.Stop();
                serverRunning = false;
                MessageBox.Show("Server shutdown");
            }
        }

        public static void StartClient(string ip, int port)
        {
            client = new TcpClient();
            client.Connect(ip, port);
            connectedToServer = true;
            MessageBox.Show($"Connected to server {ip}:{port}");
        }

        public static void StopClient()
        {
            if (connectedToServer)
            {
                client.Close();
                MessageBox.Show("Disconnected from server");
            }
            connectedToServer = false;
        }

        public static void SendTeaFile(string filePath, string key)
        {
            if (client == null || !client.Connected)
                throw new Exception("Not connected to server!");

            ServerModel sm = TeaFileEncryptor.PrepareForSending(filePath, key);
            sm.FileName = Path.GetFileName(filePath);
            NetworkStream ns = client.GetStream();
            BinaryWriter writer = new BinaryWriter(ns, Encoding.UTF8, true);

            writer.Write(sm.FileName);
            writer.Write(sm.Model);
            writer.Write(sm.Key);
            writer.Write(sm.OriginalLength);
            writer.Write(sm.Data.Length);
            writer.Write(sm.Data);
        }

        public static void SendLeaFile(string filePath, string key)
        {
            if (client == null || !client.Connected)
                throw new Exception("Not connected to server!");

            byte[] iv = new byte[16];
            ServerModel sm = LEA128.PrepareForSending(filePath, key, iv);
            sm.FileName = Path.GetFileName(filePath);

            NetworkStream ns = client.GetStream();
            BinaryWriter writer = new BinaryWriter(ns, Encoding.UTF8, true);

            writer.Write(sm.FileName);
            writer.Write(sm.Model);
            writer.Write(sm.Key);
            writer.Write(sm.OriginalLength);
            writer.Write(sm.Data.Length);
            writer.Write(sm.Data);
        }

    }
}
