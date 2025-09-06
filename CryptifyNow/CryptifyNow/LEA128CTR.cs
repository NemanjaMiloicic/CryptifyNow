using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CryptifyNow
{
    public static class LEA128
    {
        const int ROUNDS = 24;
        private static uint Rol(uint value, int bits)
        {
            return (value << bits) | (value >> (32 - bits));
        }

        public static uint[] GenerateRoundKeys(byte[] key)
        {
            if (key.Length != 16)
                throw new ArgumentException("Key must be 16 bytes (128 bits)");

            uint[] K = new uint[4];
            for (int i = 0; i < 4; i++)
                K[i] = BitConverter.ToUInt32(key, i * 4);

            uint[] delta = {
            0x9e3779b9, 0x3c6ef373, 0x78dde6e6,
            0xf1bbcdcc, 0xe3779b99, 0xc6ef3733,
            0x8dde6e67, 0x1bbcdccf, 0x3779b99e,
            0x6ef3733c, 0xdde6e678, 0xbbcdccf1,
            0x779b99e3, 0xef3733c6, 0xde6e678d,
            0xbcdccf1b, 0x79b99e37, 0xf3733c6e,
            0xe6e678dd, 0xcdccf1bb, 0x9b99e377,
            0x733c6ef3, 0x6e678dde, 0xdccf1bbc
        };

            uint[] round_keys = new uint[ROUNDS * 6];

            for (int i = 0; i < ROUNDS; i++)
            {
                K[0] = Rol((K[0] + Rol(delta[i], i)), 1);
                K[1] = Rol((K[1] + Rol(delta[i], i + 1)), 3);
                K[2] = Rol((K[2] + Rol(delta[i], i + 2)), 6);
                K[3] = Rol((K[3] + Rol(delta[i], i + 3)), 11);

                round_keys[6 * i] = K[0];
                round_keys[6 * i + 1] = K[1];
                round_keys[6 * i + 2] = K[2];
                round_keys[6 * i + 3] = K[1];
                round_keys[6 * i + 4] = K[3];
                round_keys[6 * i + 5] = K[1];
            }

            return round_keys;
        }
        public static byte[] EncryptBlock(byte[] plain_text, uint[] round_keys)
        {
            if (plain_text.Length != 16)
                throw new ArgumentException("Block must be 16 bytes");

            uint[] state = new uint[4];
            for (int i = 0; i < 4; i++)
                state[i] = BitConverter.ToUInt32(plain_text, i * 4);

            for (int i = 0; i < ROUNDS; i++)
            {
                uint k0 = round_keys[6 * i];
                uint k1 = round_keys[6 * i + 1];
                uint k2 = round_keys[6 * i + 2];
                uint k3 = round_keys[6 * i + 3];
                uint k4 = round_keys[6 * i + 4];
                uint k5 = round_keys[6 * i + 5];

                uint temp0 = Rol((state[0] ^ k0) + (state[1] ^ k1), 9);
                uint temp1 = Rol((state[1] ^ k2) + (state[2] ^ k3), 5);
                uint temp2 = Rol((state[2] ^ k4) + (state[3] ^ k5), 3);
                uint temp3 = state[0];

                state[0] = temp0;
                state[1] = temp1;
                state[2] = temp2;
                state[3] = temp3;
            }

            byte[] ciphertext = new byte[16];
            for (int i = 0; i < 4; i++)
                Array.Copy(BitConverter.GetBytes(state[i]), 0, ciphertext, i * 4, 4);

            return ciphertext;
        }

        public static byte[] EncryptCTR(byte[] key, byte[] iv, byte[] data)
        {
            if (iv.Length != 16)
                throw new ArgumentException("IV has to be 16 bytes.");

            uint[] round_keys = GenerateRoundKeys(key);
            byte[] output = new byte[data.Length];

            byte[] counter = new byte[16];
            Array.Copy(iv, counter, 16);

            int blockCount = (data.Length + 15) / 16;

            for (int i = 0; i < blockCount; i++)
            {
                byte[] encrypted_counter = EncryptBlock(counter, round_keys);

                int blockSize = Math.Min(16, data.Length - i * 16);
                for (int j = 0; j < blockSize; j++)
                {
                    output[i * 16 + j] = (byte)(data[i * 16 + j] ^ encrypted_counter[j]);
                }

                IncrementCounter(counter);
            }

            return output;
        }

        public static void EncryptFile(string input_file, string output_file, byte[] key, byte[] iv) 
        {
            if (key.Length != 16)
                throw new ArgumentException("Key must be 16 bytes (128-bit).");

            if (iv == null || iv.Length != 16)
                throw new ArgumentException("IV must be 16 bytes.");

            byte[] input_data = File.ReadAllBytes(input_file);
            byte[] result = EncryptCTR(key, iv, input_data);
            File.WriteAllBytes(output_file, result);


        }

        private static void IncrementCounter(byte[] counter)
        {
            for (int i = 15; i >= 0; i--)
            {
                if (++counter[i] != 0)
                    break;
            }
        }

        public static ServerModel PrepareForSending(string input_file, string string_key, byte[] iv)
        {
            if (iv == null || iv.Length != 16)
                throw new ArgumentException("IV must be 16 bytes.");

            byte[] key = Encoding.UTF8.GetBytes(string_key);
            if (key.Length != 16)
                throw new ArgumentException("Key must be 16 bytes (128-bit).");
            byte[] input_data = File.ReadAllBytes(input_file);
            byte[] result = EncryptCTR(key, iv, input_data);

            return new ServerModel
            {
                FileName = input_file,
                Model = "LEA",
                OriginalLength = input_data.Length,
                Data = result,
                Key = string_key
            };
        }
    }
}
