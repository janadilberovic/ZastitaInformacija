using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ZastitaInformacija.KriptoAlgoritmi
{
    public class PomRegistar
    {
            private string registar;          // npr. "010011..."
            private readonly int[] taps;      // indeksi bitova koji ulaze u XOR (feedback)

            
            public PomRegistar(int length, int[] taps)
            {
                if (length <= 0) throw new ArgumentException("length must be > 0");
                this.registar = new string('0', length);
                this.taps = taps ?? Array.Empty<int>();
            }

            
            public int Length => registar.Length;

           
            public string GetRegistar() => registar;

           
            public void SetRegistar(string value)
            {
                if (value == null || value.Length != registar.Length)
                    throw new ArgumentException("Invalid register string length.");
                registar = value;
            }

          
            public char GetBit(int index) => registar[index];

          
            public void SetBit(int index, char bit)
            {
                var arr = registar.ToCharArray();
                arr[index] = (bit == '1') ? '1' : '0';
                registar = new string(arr);
            }

            public void XorIntoIndex(int index, char bit)
            {
                if (bit != '1') return; //xor sa 0 bez promene
                var arr = registar.ToCharArray();
                arr[index] = (arr[index] == '1') ? '0' : '1'; //invertujemo
                registar = new string(arr);
            }

           //xor svih tapova za novi ulaz
            public char Feedback()
            {
                int x = 0;
                foreach (var i in taps)
                    x ^= (registar[i] == '1') ? 1 : 0;
                return (x == 1) ? '1' : '0';
            }

      
            ///shift ulevo na prvo mesto dolazi  feedback
           public void ClockOnce()
            {
                char fb = Feedback(); // bit iz tapova koji ide na pocetak
                var arr = registar.ToCharArray();
                for (int i = arr.Length - 1; i > 0; i--)
                    arr[i] = arr[i - 1];
                arr[0] = fb;
                registar = new string(arr);
            }

       
            /// forsiramo kod inicijalizacije
            /// R1->15, R2->16, R3->18, R4->10.
           
            public void ClockOnceWithLoaded(int forcedIndex, bool loaded)
            {
                ClockOnce();
                if (loaded)
                    SetBit(forcedIndex, '1');
            }
        }
    
    }
