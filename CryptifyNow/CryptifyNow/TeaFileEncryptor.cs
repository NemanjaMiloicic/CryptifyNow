using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CryptifyNow
{
    public class TeaFileEncryptor
    {
        private const int block_size = 8; 

        public static void EncryptFile(string input_file, string output_file, string key)
        {
            byte[] key_array = PrepareKey(key);
            byte[] file_bytes = File.ReadAllBytes(input_file);

            int original_length = file_bytes.Length;
            int paddedLength = ((original_length + block_size - 1) / block_size) * block_size;
            Array.Resize(ref file_bytes, paddedLength);

            Tea.Encrypt(file_bytes, key_array);

            using (FileStream fs = new FileStream(output_file, FileMode.Create, FileAccess.Write))
            using (BinaryWriter writer = new BinaryWriter(fs))
            {
                writer.Write(original_length); 
                writer.Write(file_bytes);
            }
            
        }

        public static void DecryptFile(string inputFile, string output_file, string key)
        {
            byte[] key_array = PrepareKey(key);

            using (FileStream fs = new FileStream(inputFile, FileMode.Open, FileAccess.Read))
            using (BinaryReader reader = new BinaryReader(fs))
            {
                int original_length = reader.ReadInt32(); 
                byte[] file_bytes = reader.ReadBytes((int)(fs.Length - sizeof(int)));

                Tea.Decrypt(file_bytes, key_array);

                byte[] trimmedBytes = new byte[original_length];
                Array.Copy(file_bytes, trimmedBytes, original_length);

                File.WriteAllBytes(output_file, trimmedBytes);
            }
           
        }

        private static byte[] PrepareKey(string key)
        {
            byte[] key_bytes = Encoding.UTF8.GetBytes(key);

            if (key_bytes.Length < 16)
            {
                Array.Resize(ref key_bytes, 16);
            }
            else if (key_bytes.Length > 16)
            {
                key_bytes = key_bytes.Take(16).ToArray();  
            }
            return key_bytes;
        }

        public static ServerModel PrepareForSending(string input_file, string key)
        {
            byte[] key_array = PrepareKey(key);
            byte[] file_bytes = File.ReadAllBytes(input_file);

            int original_length = file_bytes.Length;
            int paddedLength = ((original_length + block_size - 1) / block_size) * block_size;
            Array.Resize(ref file_bytes, paddedLength);

            Tea.Encrypt(file_bytes, key_array);

            return new ServerModel
            {
                FileName = input_file,
                Model = "TEA",
                Data = file_bytes,
                OriginalLength = original_length,
                Key = key
            };

        }
    }
}
