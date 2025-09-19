using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ZastitaInformacija.KriptoAlgoritmi
{
    public class SimpleSubstitution
    {
        public string Alphabet { get; }
        public string Key { get; }

        // mape za brzo prevodjenje
        private readonly Dictionary<char, char> _encMap; 
        private readonly Dictionary<char, char> _decMap; 

     
        public SimpleSubstitution(string key, string alphabet = "abcdefghijklmnopqrstuvwxyz")
        {
            if (alphabet is null) throw new ArgumentNullException(nameof(alphabet));
            if (key is null) throw new ArgumentNullException(nameof(key));

            Alphabet = alphabet;
            Key = key;

          
            var alpha = alphabet.ToLowerInvariant();
            var normKey = key.ToLowerInvariant();

            ValidateKey(normKey, alpha); 

            _encMap = new Dictionary<char, char>(alpha.Length);
            _decMap = new Dictionary<char, char>(alpha.Length);

            for (int i = 0; i < alpha.Length; i++)
            {
                char p = alpha[i];     // plain char
                char c = normKey[i];   // cipher char
                _encMap[p] = c;
                _decMap[c] = p;
            }
        }

     
        public string Encrypt(string plaintext)
        {
            if (plaintext == null) return null;
            return Transform(plaintext, _encMap);
        }

        public string Decrypt(string ciphertext)
        {
            if (ciphertext == null) return null;
            return Transform(ciphertext, _decMap);
        }

      
        public static string GenerateRandomKey(string alphabet = "abcdefghijklmnopqrstuvwxyz")
        {
            if (alphabet is null) throw new ArgumentNullException(nameof(alphabet));
            var rng = new Random();
            var chars = alphabet.ToLowerInvariant().Distinct().ToList();
            // promesaj Fisher–Yates
            for (int i = chars.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (chars[i], chars[j]) = (chars[j], chars[i]);
            }
            return new string(chars.ToArray());
        }

        private static void ValidateKey(string keyLower, string alphabetLower)
        {
            if (keyLower.Length != alphabetLower.Length)
                throw new ArgumentException("Ključ mora imati istu dužinu kao alfabet.");

            // oba skupa moraju imati iste elemente i bez duplikata
            var alphaSet = new HashSet<char>(alphabetLower);
            var keySet = new HashSet<char>(keyLower);

            if (alphaSet.Count != alphabetLower.Length)
                throw new ArgumentException("Alfabet sadrži duplikate.");

            if (keySet.Count != keyLower.Length)
                throw new ArgumentException("Ključ sadrži duplikate.");

            // svaki znak iz ključa mora postojati u alfabetu
            if (!keySet.SetEquals(alphaSet))
                throw new ArgumentException("Ključ mora biti permutacija alfabeta (isti skup znakova).");
        }

     
        private string Transform(string text, Dictionary<char, char> map)
        {
            var result = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                char lo = char.ToLowerInvariant(ch);

                if (map.TryGetValue(lo, out var mapped))
                {
                    // sacuvaj originalni case
                    result[i] = char.IsUpper(ch) ? char.ToUpperInvariant(mapped) : mapped;
                }
                else
                {
                    // znakovi van alfabeta ostaju netaknuti 
                    result[i] = ch;
                }
            }

            return new string(result);
        }
    }
}