using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ChatClient
{
    public partial class Form1 : Form
    {
        private TcpClient client;
        private NetworkStream stream;
        private Thread receiveThread;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                client = new TcpClient("127.0.0.1", 5000);
                stream = client.GetStream();

                AppendText("Connected to server...\r\n");

                receiveThread = new Thread(ReceiveMessages);
                receiveThread.IsBackground = true;
                receiveThread.Start();

                btnConnect.Enabled = false;
            }
            catch (Exception ex)
            {
                AppendText("Connection error: " + ex.Message + "\r\n");
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                if (client != null && client.Connected)
                {
                    string message = $"{txtName.Text}: {txtMessage.Text}";
                    byte[] buffer = Encoding.UTF8.GetBytes(message);
                    stream.Write(buffer, 0, buffer.Length);
                    txtMessage.Clear();
                }
            }
            catch (Exception ex)
            {
                AppendText("Send error: " + ex.Message + "\r\n");
            }
        }

        private void ReceiveMessages()
        {
            try
            {
                byte[] buffer = new byte[1024];
                int bytesRead;

                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    AppendText(message + "\r\n");
                }
            }
            catch
            {
                AppendText("Disconnected from server.\r\n");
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

        private void btnSend_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (client != null && client.Connected)
                {
                    string message = $"{txtName.Text}: {txtMessage.Text}";
                    byte[] buffer = Encoding.UTF8.GetBytes(message);
                    stream.Write(buffer, 0, buffer.Length);
                    txtMessage.Clear();
                }
            }
            catch (Exception ex)
            {
                AppendText("Send error: " + ex.Message + "\r\n");
            }

        }

        private void btnConnect_Click_1(object sender, EventArgs e)
        {
          
            try
            {
                // Server'a bağlan
                client = new TcpClient("127.0.0.1", 5000);
                stream = client.GetStream();

                // Client txtChat'e bilgi yaz
                AppendText("Connected to server...\r\n");

                // Mesajları almak için thread başlat
                receiveThread = new Thread(ReceiveMessages);
                receiveThread.IsBackground = true;
                receiveThread.Start();

                // Connect butonunu devre dışı bırak
                btnConnect.Enabled = false;
            }
            catch (Exception ex)
            {
                AppendText("Connection error: " + ex.Message + "\r\n");
            }
        }

    }
}

