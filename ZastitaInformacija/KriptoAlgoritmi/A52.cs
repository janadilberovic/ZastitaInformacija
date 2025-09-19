using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ZastitaInformacija.KriptoAlgoritmi
{
    public class A52
    {
        private readonly PomRegistar R1;
        private readonly PomRegistar R2;
        private readonly PomRegistar R3;
        private readonly PomRegistar R4;

        // Odlozeni izlaz 0 ili 1
        private int _delayBit = 0;

        public A52()
        {
           
            R1 = new PomRegistar(19, new[] { 18, 17, 16, 13 });
            R2 = new PomRegistar(22, new[] { 21, 20 });
            R3 = new PomRegistar(23, new[] { 22, 21, 20, 7 });
            R4 = new PomRegistar(17, new[] { 16, 11 });
        }

       //pomocne 

        private static bool B(char c) => c == '1';
        private static int Bit(bool b) => b ? 1 : 0;

        //fja parnosti
        private static bool Majority3(bool a, bool b, bool c)
        {
            int s = (a ? 1 : 0) + (b ? 1 : 0) + (c ? 1 : 0);
            return s >= 2;
        }

        private void ResetRegisters()
        {
            R1.SetRegistar(new string('0', R1.Length));
            R2.SetRegistar(new string('0', R2.Length));
            R3.SetRegistar(new string('0', R3.Length));
            R4.SetRegistar(new string('0', R4.Length));
            _delayBit = 0;
        }

        // Core clocking 

       
        /// allP=true  - klokuj R1,R2,R3 bez kontrole (key/frame load).
        /// loaded=true - SAMO tada posle clock-a forsiraj 1 u: R1[15], R2[16], R3[18], R4[10].
        /// R4 se UVEK klokuje, i takodje reaguje na 'loaded'.
        
        private void Clock(bool allP, bool loaded)
        {
            //uzimam kontrolne bitove iz r4
            bool r4b10 = B(R4.GetBit(10)); //za r1
            bool r4b3 = B(R4.GetBit(3));   ///Za r2
            bool r4b7 = B(R4.GetBit(7));    //za r3
            bool maj = Majority3(r4b10, r4b3, r4b7);

            // R1..R3: ili svi (allP), ili po saglasnosti sa majority
            if (allP || (r4b10 == maj)) R1.ClockOnceWithLoaded(15, loaded);
            if (allP || (r4b3 == maj)) R2.ClockOnceWithLoaded(16, loaded);
            if (allP || (r4b7 == maj)) R3.ClockOnceWithLoaded(18, loaded);

            // R4 uvek klokuje; 'loaded' ga tera da posle clock-a forsira R4[10]=1
            R4.ClockOnceWithLoaded(10, loaded);
        }

      
        // izlazni bit
       
        private int GetBit()
        {
            // top bits R1[18], R2[21], R3[22] xor sa svima
            int top = (B(R1.GetBit(18)) ? 1 : 0)
                    ^ (B(R2.GetBit(21)) ? 1 : 0)
                    ^ (B(R3.GetBit(22)) ? 1 : 0);

            // racunam fju parnosti za po 3 bita iz registara za dalji tok podataka
            bool t1 = Majority3(B(R1.GetBit(15)), !B(R1.GetBit(14)), B(R1.GetBit(12)));
            bool t2 = Majority3(!B(R2.GetBit(16)), B(R2.GetBit(13)), B(R2.GetBit(9)));
            bool t3 = Majority3(B(R3.GetBit(18)), B(R3.GetBit(16)), !B(R3.GetBit(13)));

            int now = _delayBit;                  // vracamo prethodno izracunat bit
            _delayBit = top ^ Bit(t1) ^ Bit(t2) ^ Bit(t3); // pripremi sledeci
            return now;
        }

        
        /// uctava 64-bitni kljuc (key[0] LSB first) i 22-bitni frame (LSB first),
        /// odradi 100 clockova za mesanje, i jednom pozove GetBit() da napuni odlozeni bit.
        public void KeySetup(byte[] key8, uint frame22)
        {
            if (key8 == null || key8.Length != 8)
                throw new ArgumentException("A52.KeySetup: key8 mora imati tačno 8 bajtova (64 bita).");
            //sve nule
            ResetRegisters();

            // ucitavanje 64 bita kljuca (allP=1 r4 nema kontrolu, loaded=false)
            for (int i = 0; i < 64; i++)
            {
                //true za allp, false za loaded
                Clock(true,false);
                int kb = (key8[i / 8] >> (i & 7)) & 1; 
                char kc = (kb == 1) ? '1' : '0'; // za novi bit
                // XOR u LSB (index 0)
                R1.XorIntoIndex(0, kc);
                R2.XorIntoIndex(0, kc);
                R3.XorIntoIndex(0, kc);
                R4.XorIntoIndex(0, kc);
            }

            // ucitavanje 22 bita frame-a (allP=1; loaded=true SAMO za poslednji bit)
            for (int i = 0; i < 22; i++)
            {
                
                bool loaded = (i == 21);
                Clock(allP: true, loaded: loaded);
                int fb = (int)((frame22 >> i) & 1U); // LSB first
                char fc = (fb == 1) ? '1' : '0';
                R1.XorIntoIndex(0, fc);
                R2.XorIntoIndex(0, fc);
                R3.XorIntoIndex(0, fc);
                R4.XorIntoIndex(0, fc);
            }

            // Mesanje: 100 clockova sa majority pravilom (allP=0, loaded=false)
            for (int i = 0; i < 100; i++)
                Clock(allP: false, loaded: false);

            // napuni odlozeni bit (ne menja stanje registara)
            GetBit();
        }

        // keystream

        public int NextKeystreamBit()
        {
            Clock(allP: false, loaded: false);
            return GetBit(); // 0 ili 1
        }
        public byte[] NextBytes(int n)
        {
            var outBuf = new byte[n];
            int totalBits = n * 8;
            for (int i = 0; i < totalBits; i++)
            {
                int bit = NextKeystreamBit();             // 0/1
                int bitPos = 7 - (i & 7);                 // MSB-first
                outBuf[i / 8] |= (byte)(bit << bitPos);
            }
            return outBuf;
        }

       

    
        public (byte[] AtoB, byte[] BtoA) Run228()
        {
            var AtoB = new byte[15]; // 114 bitova = 15 bajtova
            var BtoA = new byte[15];

            // A->B: 114 bitova
            for (int i = 0; i < 114; i++)
            {
                Clock(false, false);
                int bit = GetBit();
                int pos = 7 - (i & 7);
                AtoB[i / 8] |= (byte)(bit << pos);
            }
            // B->A: 114 bitova
            for (int i = 0; i < 114; i++)
            {
                Clock(false, false);
                int bit = GetBit();
                int pos = 7 - (i & 7);
                BtoA[i / 8] |= (byte)(bit << pos);
            }
            return (AtoB, BtoA);
        }

    }
}