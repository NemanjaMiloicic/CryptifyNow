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
    public partial class Settings : Form
    {
        public static string XFolderPath { get; set; } = @"C:\X";
        public static string TargetFolderPath { get; set; } = @"C:\Target";
        public Settings()
        {
            InitializeComponent();
        }

        private void XBtn_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    XFolderPath = dialog.SelectedPath;
                    MessageBox.Show($"X folder set to: {XFolderPath}");
                }
            }
        }

        private void TargetBtn_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    TargetFolderPath = dialog.SelectedPath;
                    MessageBox.Show($"Target folder set to: {TargetFolderPath}");
                }
            }
        }
    }
}
