using System;
using System.Collections.Generic;
using System.Text;

// bu class random string üretmek üzere yazýlmýþtýr 

namespace RaFiGe
{
    class Random_String
    {
        protected Random r = new Random();  // protected ki baþka bir classtan ulaþýlmasýn
        public string olustur(string tm, int mn, int mx)
        {            
            char[] tema = tm.ToCharArray(); // gelen tema karakter dizisine çevriliyor
            int b = r.Next(mn, mx+1);  // boyut random..          
            for (int i = 0; i < tema.Length; i++) // kontrol yapýlarak gerekli deðiþiklikler yapýlýyor
            {
                if (tema[i] == '*')
                {
                    tema[i] = alfanumerik(); 
                }
                else if(tema[i] == '#')
                {
                    tema[i] = numerik();
                }
            }
            string donen = new string(tema); // tekrar string ol
            donen = donen.Substring(0, b); // boyuta uy
            return donen; // dön
        }
        
        protected char alfanumerik() // random alfanumerik karakterler döndür
        {
            int ch = r.Next(0, 3);
            char c = ' ';

            switch (ch)
            {
                case 0:
                    c = (char)((int)'0' + r.Next(0, 10));
                    break;
                case 1:
                    c = (char)((int)'a' + r.Next(0,27));
                    break;
                case 2:
                    c = (char)((int)'A' + r.Next(0, 27));
                    break;
            }
            return c;
        }

        protected char numerik() // random rakam
        {
            char c = (char)((int)'0' + r.Next(0, 10));
            return c;
        }
    }
}
