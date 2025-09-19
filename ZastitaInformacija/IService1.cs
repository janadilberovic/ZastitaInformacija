using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace ZastitaInformacija
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    public interface IService1
    {

        [OperationContract]
        string GetData(int value);

        [OperationContract]
        CompositeType GetDataUsingDataContract(CompositeType composite);

        // TODO: Add your service operations here
        [OperationContract]
        string EncryptSimpleSubstitution(string plainText, string key);

        [OperationContract]
        string DecryptSimpleSubstitution(string cipherText, string key);

        [OperationContract]
        byte[] EncryptA52(byte[] plaintext, byte[] key8, int frame22);

        [OperationContract]
        byte[] DecryptA52(byte[] ciphertext, byte[] key8, int frame22);

        [OperationContract]
        byte[] EncryptA52_CTR(byte[] plaintext, byte[] key8, int frame22, uint nonce);

        [OperationContract]
        byte[] DecryptA52_CTR(byte[] ciphertext, byte[] key8, int frame22, uint nonce);
        [OperationContract]
        byte[] ComputeMD5(byte[] data);                  // 16 bajtova

        [OperationContract]
        string ComputeMD5Hex(byte[] data, bool upper);   // 32-hex string

        [OperationContract]
        string ComputeMD5OfString(string text, bool upper);
    }


    // Use a data contract as illustrated in the sample below to add composite types to service operations.
    [DataContract]
    public class CompositeType
    {
        bool boolValue = true;
        string stringValue = "Hello ";

        [DataMember]
        public bool BoolValue
        {
            get { return boolValue; }
            set { boolValue = value; }
        }

        [DataMember]
        public string StringValue
        {
            get { return stringValue; }
            set { stringValue = value; }
        }
    }
}
