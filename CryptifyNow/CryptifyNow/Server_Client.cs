using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CryptifyNow
{
    public partial class Server_Client : Form
    {
        public Server_Client()
        {
            InitializeComponent();
        }

        private void listenBtn_Click(object sender, EventArgs e)
        {
            Task task = Task.Run(() =>
            {
                TCP.StartServer(Convert.ToInt32(portTxt1.Text));
            });
            stopServerBtn.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Task task = Task.Run(() =>
            {
                TCP.StartClient(ipTxt.Text , Convert.ToInt32(portTxt2.Text));
            });
            stopClientBtn.Enabled = true;
        }

        private void stopServerBtn_Click(object sender, EventArgs e)
        {
            if (TCP.serverRunning)
            {
                TCP.StopServer();
                stopServerBtn.Enabled = false;
            }
        }

        private void stopClientBtn_Click(object sender, EventArgs e)
        {
            TCP.StopClient();
            stopClientBtn.Enabled = false;
        }
    }
}
