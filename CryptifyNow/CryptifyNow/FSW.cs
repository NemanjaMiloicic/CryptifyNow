using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace CryptifyNow
{
    public static class FSW
    {
        public static FileSystemWatcher fsw;
        public static ListBox logListBox;
        public static string[] StartFSW(ListBox listBox)
        {
            if (fsw != null)
                return null;

            logListBox = listBox;
            fsw = new FileSystemWatcher();
            fsw.Path = Settings.TargetFolderPath;
            fsw.Filter = "*.*";
            fsw.NotifyFilter = NotifyFilters.FileName;
            fsw.Created += Fsw_Created;
            fsw.EnableRaisingEvents = true;

            return Directory.GetFiles(Settings.TargetFolderPath)
                    .Select(f => Path.GetFileName(f))
                    .ToArray();
        }

        public static void StopFileWatcher()
        {
            if (fsw != null)
            {
                fsw.EnableRaisingEvents = false;
                fsw.Created -= Fsw_Created;
                fsw.Dispose();
                fsw = null;
            }
        }

        public static void Fsw_Created(object sender, FileSystemEventArgs e)
        {
            try
            {
                string inputFile = e.FullPath;
                string fileName = Path.GetFileName(inputFile);
                string outputFile = Path.Combine(Settings.XFolderPath, fileName);

                while (IsFileLocked(inputFile))
                    Thread.Sleep(50);

                logListBox.Items.Add(fileName);
                Form mainForm = Application.OpenForms[0];
                mainForm.Invoke(new Action(() =>
                {
                    
                    string algorithm = "";
                    DialogResult algResult = MessageBox.Show(
                        $"File {fileName} added.\nDo you want TEA? (No = LEA)",
                        "Choose encryption algorithm",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question
                    );

                    if (algResult == DialogResult.Cancel)
                        return;

                    algorithm = (algResult == DialogResult.Yes) ? "TEA" : "LEA";

                    string key = ShowInputDialog("Input key (16 characters):", "Key for encryption");

                    if (string.IsNullOrEmpty(key) || key.Length != 16)
                    {
                        MessageBox.Show("Key must be 16 characters long!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    EncryptFile(algorithm, inputFile, outputFile, key);


                    MessageBox.Show($"File {fileName} encrypted!", "Success");
                }));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error encrypting file: " + ex.Message);
            }
        }

        public static bool IsFileLocked(string file)
        {
            try
            {
                using (FileStream stream = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    return false;
                }
            }
            catch
            {
                return true;
            }
        }

        public static void EncryptFile(string algorithm, string input_file, string output_file, string key)
        {
            if (algorithm == "TEA")
            {
                TeaFileEncryptor.EncryptFile(input_file, output_file, key);
            }
            else if (algorithm == "LEA")
            {
                byte[] keyBytes = Encoding.UTF8.GetBytes(key);
                byte[] iv = new byte[16];
                byte[] inputData = File.ReadAllBytes(input_file);
                byte[] outputData = LEA128.EncryptCTR(keyBytes, iv, inputData);
                File.WriteAllBytes(output_file, outputData);
            }
        }

        public static string ShowInputDialog(string text, string caption)
        {
            Form prompt = new Form()
            {
                Width = 300,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen
            };
            Label textLabel = new Label() { Left = 20, Top = 20, Text = text, Width = 240 };
            TextBox inputBox = new TextBox() { Left = 20, Top = 50, Width = 240 };
            Button confirmation = new Button() { Text = "OK", Left = 180, Width = 80, Top = 80, DialogResult = DialogResult.OK };

            confirmation.Click += (sender, e) => { prompt.Close(); };
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(inputBox);
            prompt.AcceptButton = confirmation;

            return prompt.ShowDialog() == DialogResult.OK ? inputBox.Text : "";
        }
    }
}
