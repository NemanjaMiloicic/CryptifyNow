using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptifyNow
{
    public class ServerModel
    {
        public string FileName { get; set; }
        public string Model { get; set; }
        public byte[] Data { get; set; }
        public int OriginalLength { get; set; }
        public string Key { get; set; }
    }
}
