using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CryptifyNow
{
    public partial class CryptifyNow : Form
    {

        

        public static string FilePath { get; set; }
        public static string FileName { get; set; }

        public ListBox lb => lb1; 
        public CryptifyNow()
        {
            InitializeComponent();
            Tea_rb.Checked = true;
            Key_txt.Text = "1234567890123698";
            


        }

        private void CryptifyNow_Load(object sender, EventArgs e)
        {
            
        }

        private void Crypt_btn_Click(object sender, EventArgs e)
        {
            if (Tea_rb.Checked == true)
            {
                Error_lbl.Visible = false;
                string key = Key_txt.Text; 
                string input_file = FilePath; 
                string output_file = Path.Combine(Settings.XFolderPath, $"crypted_{FileName}");
                try
                {
                    Task task = Task.Run(() => 
                    {
                        TeaFileEncryptor.EncryptFile(input_file, output_file, key);
                        
                        
                        MessageBox.Show($"File encrypted successfully: {output_file}");
                    });
                }
                catch(Exception ex) 
                {
                    Error_lbl.Visible = true;
                    Error_lbl.Text = ex.Message;
                }
            }
            else if (Lea_rb.Checked == true)
            {
                Error_lbl.Visible = false;
                string key = Key_txt.Text; 
                string input_file = FilePath; 
                string output_file = Path.Combine(Settings.XFolderPath, $"crypted_{FileName}");

                byte[] iv = new byte[16];
                byte[] keyBytes = Encoding.UTF8.GetBytes(key);
                try
                {
                    Task task = Task.Run(() =>
                    {
                        LEA128.EncryptFile(input_file, output_file, keyBytes, iv);
                        MessageBox.Show($"File encrypted successfully: {output_file}");
                    });
                }
                catch (Exception ex)
                {
                    Error_lbl.Visible = true;
                    Error_lbl.Text = ex.Message;
                }

            }

        }

        private void Decrypt_btn_Click(object sender, EventArgs e)
        {
            if (Tea_rb.Checked == true)
            {
                Error_lbl.Visible = false;
                string key = Key_txt.Text; 
                string input_file = FilePath; 
                string output_file = Path.Combine(Settings.XFolderPath, $"decrypted_{FileName}");
                try
                {
                    Task task = Task.Run(() =>
                    {
                        TeaFileEncryptor.DecryptFile(input_file, output_file, key);
                        MessageBox.Show($"File decrypted successfully: {output_file}");
                    });
                }
                catch (Exception ex)
                {
                    Error_lbl.Visible = true;
                    Error_lbl.Text = ex.Message;
                }
            }
            else if (Lea_rb.Checked == true) 
            {
                Error_lbl.Visible = false;
                string key = Key_txt.Text; 
                string input_file = FilePath; 
                string output_file = Path.Combine(Settings.XFolderPath, $"decrypted_{FileName}");

                byte[] iv = new byte[16];
                byte[] keyBytes = Encoding.UTF8.GetBytes(key);

                try
                {
                    Task task = Task.Run(() =>
                    {
                        LEA128.EncryptFile(input_file, output_file, keyBytes, iv);
                        MessageBox.Show($"File decrypted successfully: {output_file}");
                    });
                }
                catch (Exception ex)
                {
                    Error_lbl.Visible = true;
                    Error_lbl.Text = ex.Message;
                }


            }
        }

        private void Data_lbl_Click(object sender, EventArgs e)
        {

        }

        private void cryptAndSend_Click(object sender, EventArgs e)
        {
            if (Tea_rb.Checked)
            {
                try
                {
                    MessageBox.Show(FilePath);
                    TCP.SendTeaFile(FilePath, Key_txt.Text);
                    MessageBox.Show("Succesfully sent file");

                }
                catch (Exception ex)
                {
                    Error_lbl.Visible = true;
                    Error_lbl.Text = ex.Message;
                }
            }
            else if (Lea_rb.Checked) 
            {
                try
                {
                    TCP.SendLeaFile(FilePath, Key_txt.Text);
                    MessageBox.Show("Succesfully sent file");
                }
                catch (Exception ex) 
                {
                    Error_lbl.Visible = true;
                    Error_lbl.Text = ex.Message;
                }
            }
        }

        private void chooseFileBtn_Click(object sender, EventArgs e)
        {
            FilePath = SelectFile();
            if (!string.IsNullOrEmpty(FilePath)) 
            {
                cryptAndSend.Enabled = true;
                Crypt_btn.Enabled = true;
                Decrypt_btn.Enabled = true;
            }
        }

        private string SelectFile()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Choose file to crypt/decrypt";
                ofd.Filter = "Every file|*.*"; 
                ofd.Multiselect = false; 

                DialogResult result = ofd.ShowDialog();

                if (result == DialogResult.OK)
                {
                    FileName = Path.GetFileName(ofd.FileName);
                    return ofd.FileName; 
                }
                else
                {
                    return null;
                }
            }
        }

        private void fswCb_CheckedChanged(object sender, EventArgs e)
        {
            if (fswCb.Checked)
            {
                lb1.Visible = true;
                string[] existing_files = FSW.StartFSW(lb1);
                if (existing_files != null) 
                {
                    foreach (var file in existing_files)
                    {
                        lb1.Items.Add(file);
                    }
                }
                MessageBox.Show("File watcher started.");
            }
            else
            {
                lb1.Visible = false;
                lb1.Items.Clear();
                FSW.StopFileWatcher();
                MessageBox.Show("File watcher stopped.");
            }
        }
    }
}
