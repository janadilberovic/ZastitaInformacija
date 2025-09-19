using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace ZastitaInformacija.HesAlgoritmi
{
    public class MD5Hash
    {
        private static MD5Hash _instance;
        public static MD5Hash Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new MD5Hash();
                return _instance;
            }
        }
        private MD5Hash() { }
        //bitovi za rotaciju u rundama
        private static readonly int[] S = {
            7,12,17,22, 7,12,17,22, 7,12,17,22, 7,12,17,22,
            5,9,14,20,  5,9,14,20,  5,9,14,20,  5,9,14,20,
            4,11,16,23, 4,11,16,23, 4,11,16,23, 4,11,16,23,
            6,10,15,21, 6,10,15,21, 6,10,15,21, 6,10,15,21
        };
        //konstante inicijalizujem u konstr
        private static readonly uint[] K;

        private const uint A0_INIT = 0x67452301U;
        private const uint B0_INIT = 0xEFCDAB89U;
        private const uint C0_INIT = 0x98BADCFEU;
        private const uint D0_INIT = 0x10325476U;

        static MD5Hash()
        {
            K = new uint[64];
            for (int i = 0; i < 64; i++)
                K[i] = (uint)Math.Floor(Math.Abs(Math.Sin(i + 1)) * (1L << 32));
        }

        private static uint LeftRotate(uint x, int c) => (x << c) | (x >> (32 - c));

        public byte[] ComputeHash(byte[] data)
        {
            int len = data.Length;
            ulong bitLen = (ulong)len * 8UL;

            int newLen = ((len + 8) >> 6) + 1;
            newLen <<= 6;

            byte[] msg = new byte[newLen];
            Buffer.BlockCopy(data, 0, msg, 0, len);
            msg[len] = 0x80;
            var lenBytes = BitConverter.GetBytes(bitLen);
            Buffer.BlockCopy(lenBytes, 0, msg, newLen - 8, 8);

            uint a0 = A0_INIT, b0 = B0_INIT, c0 = C0_INIT, d0 = D0_INIT;
            //w nam sadrzi rec od 512 bita kao 16 reci od po 32
            //znaci 512 bita razbijam na 16*32
            uint[] w = new uint[16];

            for (int offset = 0; offset < newLen; offset += 64)
            {
                for (int i = 0; i < 16; i++)
                    w[i] = BitConverter.ToUInt32(msg, offset + i * 4);

                uint A = a0, B = b0, C = c0, D = d0;
                //64 runde 
                for (int i = 0; i < 64; i++)
                {
                    uint f, g;
                    //moram da izracunam f zavisi od faze iteracije
                    if (i < 16) { f = (B & C) | (~B & D); g = (uint)i; }
                    else if (i < 32) { f = (D & B) | (~D & C); g = (uint)((5 * i + 1) % 16); }
                    else if (i < 48) { f = B ^ C ^ D; g = (uint)((3 * i + 5) % 16); }
                    else { f = C ^ (B | ~D); g = (uint)((7 * i) % 16); }

                    uint tmp = D;
                    D = C;
                    C = B;
                    unchecked
                    {
                        B = B + LeftRotate(A + f + K[i] + w[g], S[i]);
                    }
                    A = tmp;
                }
                //posle 64 runde sabiramo sa globalnim
                unchecked
                {
                    a0 += A; b0 += B; c0 += C; d0 += D;
                }
            }

            byte[] digest = new byte[16];
            Buffer.BlockCopy(BitConverter.GetBytes(a0), 0, digest, 0, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(b0), 0, digest, 4, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(c0), 0, digest, 8, 4);
            Buffer.BlockCopy(BitConverter.GetBytes(d0), 0, digest, 12, 4);
            return digest;
        }

        public string ComputeHashHex(byte[] data, bool upper = false)
        {
            var h = ComputeHash(data);
            var sb = new StringBuilder(h.Length * 2);
            foreach (var b in h)
                sb.Append(b.ToString(upper ? "X2" : "x2"));
            return sb.ToString();
        }
    }
}