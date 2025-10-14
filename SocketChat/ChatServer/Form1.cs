using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ChatServer
{
    public partial class Form1 : Form
    {
        private TcpListener server;
        private Thread listenThread;
        private List<TcpClient> clients = new List<TcpClient>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            listenThread = new Thread(StartServer);
            listenThread.IsBackground = true;
            listenThread.Start();
            AppendText("Server started...\r\n");
            btnStart.Enabled = false;
        }

        private void StartServer()
        {
            try
            {
                server = new TcpListener(IPAddress.Any, 5000);
                server.Start();

                while (true)
                {
                    TcpClient client = server.AcceptTcpClient();
                    clients.Add(client);
                    AppendText("New client connected!\r\n");
                    lstClients.Invoke((MethodInvoker)(() => lstClients.Items.Add(client.Client.RemoteEndPoint.ToString())));

                    Thread clientThread = new Thread(() => HandleClient(client));
                    clientThread.IsBackground = true;
                    clientThread.Start();
                }
            }
            catch (Exception ex)
            {
                AppendText("Error: " + ex.Message + "\r\n");
            }
        }

        private void HandleClient(TcpClient client)
        {
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[1024];
            int bytesRead;

            try
            {
                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    AppendText("Client: " + message + "\r\n");
                    BroadcastMessage("Client: " + message, client);
                }
            }
            catch
            {
                AppendText("Client disconnected.\r\n");
                clients.Remove(client);
                lstClients.Invoke((MethodInvoker)(() => lstClients.Items.Remove(client.Client.RemoteEndPoint.ToString())));
            }
        }

        private void BroadcastMessage(string message, TcpClient excludeClient)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(message);
            foreach (TcpClient client in clients)
            {
                if (client != excludeClient)
                {
                    try
                    {
                        client.GetStream().Write(buffer, 0, buffer.Length);
                    }
                    catch { }
                }
            }
        }

        private void AppendText(string text)
        {
            if (txtChat.InvokeRequired)
            {
                txtChat.Invoke((MethodInvoker)(() => txtChat.AppendText(text)));
            }
            else
            {
                txtChat.AppendText(text);
            }
        }

        private void btnStart_Click_1(object sender, EventArgs e)
        {
          
            listenThread = new Thread(StartServer);
            listenThread.IsBackground = true;
            listenThread.Start();
            AppendText("Server started...\r\n");
            btnStart.Enabled = false;
        }

    }
}

