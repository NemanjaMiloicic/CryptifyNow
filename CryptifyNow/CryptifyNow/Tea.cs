using System;
using System.Text;

namespace CryptifyNow
{
    public class Tea
    {
        private const uint DELTA = 0x9e3779b9;
        private const int NUM_ROUNDS = 32;
        private const int block_size = 8;


        public static void EncryptBlock(byte[] v, byte[] k)
        {
            uint v0 = BitConverter.ToUInt32(v, 0); 
            uint v1 = BitConverter.ToUInt32(v, 4); 

            uint k0 = BitConverter.ToUInt32(k, 0);
            uint k1 = BitConverter.ToUInt32(k, 4);
            uint k2 = BitConverter.ToUInt32(k, 8);
            uint k3 = BitConverter.ToUInt32(k, 12); 

            uint sum = 0;
            uint delta = DELTA;

            for (int i = 0; i < NUM_ROUNDS; i++)
            {
                sum += delta;
                v0 += ((v1 << 4) + k0) ^ (v1 + sum) ^ ((v1 >> 5) + k1);
                v1 += ((v0 << 4) + k2) ^ (v0 + sum) ^ ((v0 >> 5) + k3);
            }
                
            BitConverter.GetBytes(v0).CopyTo(v, 0); 
            BitConverter.GetBytes(v1).CopyTo(v, 4); 
        }

        public static void Encrypt(byte[] v, byte[] k) 
        {
            if (k.Length != 16)
                throw new Exception("Key should be 128 bits (16 bytes)");
            if (v.Length < block_size) 
                throw new Exception("Data should be 64 bits minimum (8 bytes)");
            double blocks =(double)v.Length / block_size;
            for (int i = 0; i < blocks; i++) 
            {
                    byte[] block = new byte[block_size];
                    Array.Copy(v, i * block_size, block, 0, block_size); 
                    EncryptBlock(block, k);
                    Array.Copy(block, 0, v, i * block_size, block_size); 
            }
        }

        public static void Decrypt(byte[] v, byte[] k) 
        {
            if (k.Length != 16)
                throw new Exception("Key should be 128 bits (16 bytes)");
            if (v.Length < block_size) 
                throw new Exception("Data should be 64 bits minimum (8 bytes)");
            double blocks = (double)v.Length / block_size;
            for (int i = 0; i < blocks; i++)
            {
                    byte[] block = new byte[block_size];
                    Array.Copy(v, i * block_size, block, 0, block_size); 
                    DecryptBlock(block, k); 
                    Array.Copy(block, 0, v, i * block_size, block_size); 
            }
        }

        public static void DecryptBlock(byte[] v, byte[] k)
        {
            uint v0 = BitConverter.ToUInt32(v, 0); 
            uint v1 = BitConverter.ToUInt32(v, 4); 
            uint sum = 0xc6ef3720;
            uint delta = DELTA;


            uint k0 = BitConverter.ToUInt32(k, 0); 
            uint k1 = BitConverter.ToUInt32(k, 4);
            uint k2 = BitConverter.ToUInt32(k, 8);
            uint k3 = BitConverter.ToUInt32(k, 12); 

            for (int i = 0; i<NUM_ROUNDS;i++)
            {
                v1 -= ((v0 << 4) + k2) ^ (v0 + sum) ^ ((v0 >> 5) + k3);
                v0 -= ((v1 << 4) + k0) ^ (v1 + sum) ^ ((v1 >> 5) + k1);
                sum -= delta;
            }
            BitConverter.GetBytes(v0).CopyTo(v, 0);
            BitConverter.GetBytes(v1).CopyTo(v, 4);

        }

       
    }
}