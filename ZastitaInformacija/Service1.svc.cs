using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using ZastitaInformacija.HesAlgoritmi;
using ZastitaInformacija.KriptoAlgoritmi;

namespace ZastitaInformacija
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class Service1 : IService1
    {
        SimpleSubstitution SimpleSubstitution;

        public byte[] ComputeMD5(byte[] data)
        {
            if (data == null) data = new byte[0];
            return MD5Hash.Instance.ComputeHash(data);
        }

        public string ComputeMD5Hex(byte[] data, bool upper)
        {

            if (data == null) data = new byte[0];
            return MD5Hash.Instance.ComputeHashHex(data, upper);
        }

        public string ComputeMD5OfString(string text, bool upper)
        {
            var bytes = Encoding.UTF8.GetBytes(text ?? string.Empty);
            return MD5Hash.Instance.ComputeHashHex(bytes, upper);
        }

        public byte[] DecryptA52(byte[] ciphertext, byte[] key8, int frame22)
        {
            return EncryptA52(ciphertext, key8, frame22);
        }

        public byte[] DecryptA52_CTR(byte[] ciphertext, byte[] key8, int frame22, uint nonce)
        {
              return EncryptA52_CTR(ciphertext, key8, frame22, nonce);
        }

        public string DecryptSimpleSubstitution(string cipherText, string key)
        {
            SimpleSubstitution = new SimpleSubstitution(key);
            string plaintxt = SimpleSubstitution.Decrypt(cipherText);
            return plaintxt;
        }

        public byte[] EncryptA52(byte[] plaintext, byte[] key8, int frame22)
        {
            if (plaintext == null) throw new ArgumentNullException(nameof(plaintext));
            if (key8 == null || key8.Length != 8)
                throw new FaultException("A5/2: ključ mora imati tačno 8 bajtova (64 bita).");
            if (frame22 < 0 || frame22 >= (1 << 22))
                throw new FaultException("A5/2: frame22 mora biti u opsegu [0 .. 2^22-1].");

            var a52 = new A52();
            a52.KeySetup(key8, (uint)frame22);

            // keystream iste duzine i XOR-uj
            var ks = a52.NextBytes(plaintext.Length);
            var ciphertext = new byte[plaintext.Length];
            for (int i = 0; i < plaintext.Length; i++)
                ciphertext[i] = (byte)(plaintext[i] ^ ks[i]);

            return ciphertext;
        }

        public byte[] EncryptA52_CTR(byte[] plaintext, byte[] key8, int frame22, uint nonce)
        {
            if (plaintext == null) throw new ArgumentNullException(nameof(plaintext));
            if (key8 == null || key8.Length != 8)
                throw new FaultException("A5/2: ključ mora imati tačno 8 bajtova (64 bita).");
            if (frame22 < 0 || frame22 >= (1 << 22))
                throw new FaultException("A5/2: frame22 mora biti u opsegu [0 .. 2^22-1].");

            var output = new byte[plaintext.Length];

           //ovo nam je hardcodirano
            const int BLOCK = 28;

            int counter = 0;
            int offset = 0; //pamtimo dokle smo stali

            while (offset < plaintext.Length)
            {
                // pravimo ctr frame sa frame nonce i counter imamo masku da bi dobili 22b
                uint ctrFrame = (uint)((frame22 ^ (int)((nonce + (uint)counter) & 0x3FFFFF)) & 0x3FFFFF);

                var a52 = new A52();
                a52.KeySetup(key8, ctrFrame);

                int take = Math.Min(BLOCK, plaintext.Length - offset); //ako je preostali text manji od bloka
                byte[] ks = a52.NextBytes(take);   // NextBytes treba da već odbaci prvih 99/100 bitova

                for (int i = 0; i < take; i++)
                    output[offset + i] = (byte)(plaintext[offset + i] ^ ks[i]); //xor sa keystream

                offset += take;//da nastavimo dalje
                counter += 1;//za novi ctr frame
            }

            return output;
        }

        public string EncryptSimpleSubstitution(string plainText, string key)
        {
            SimpleSubstitution = new SimpleSubstitution(key);
            string ciphertxt = SimpleSubstitution.Encrypt(plainText);
            return ciphertxt;
        }

        public string GetData(int value)
        {
            return string.Format("You entered: {0}", value);
        }

        public CompositeType GetDataUsingDataContract(CompositeType composite)
        {
            if (composite == null)
            {
                throw new ArgumentNullException("composite");
            }
            if (composite.BoolValue)
            {
                composite.StringValue += "Suffix";
            }
            return composite;
        }
    }
}
