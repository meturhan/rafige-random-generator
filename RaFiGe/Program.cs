using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace RaFiGe
{
    class Program
    {
        static unsafe void Main(string[] args)
        {
            Format_Oku FO = new Format_Oku(); // Format dosyasýný okuma classýndan bir nesne
            Random rand = new Random(); //random nesnesi
            Random_String r_s = new Random_String(); // random string classýndan bir nesne
            string[,] format_matrisi = FO.oku(args[0]); // format file okunuyor
            FileStream fiSt = new FileStream(args[1], FileMode.OpenOrCreate); // data file açýlýyor
            int kayit_say = Convert.ToInt32(args[2]) ;  // oluþturulacak kayýt sayýsý          
            while (kayit_say > 0) // herbir kayýt için
            {
                for (int i = 0; i < format_matrisi.GetLength(0); i++) // format matrisindeki herbir line için
                {
                    if (format_matrisi[i, 1] == "String") // string ise
                    {
                        string[] mnmx; // sýnýrlarýn string olarak tutulacaðý dizi
                        string randomString; // random oluþturulacak string
                        int mn, mx; // sýnýrlar
                        int boyut = Convert.ToInt16(format_matrisi[i, 2]); // dosyada kaplayacaðý alan
                        byte[] b = new byte[boyut]; // dosyada kaplayacaðý alan miktarýnca hafýzadan alan alýnýyor
                        mnmx = format_matrisi[i, 3].Split('-'); // sýnýrlar alýnýyor
                        mn = Convert.ToInt32(mnmx[0]);// sýnýrlar integerlara çevriliyor
                        mx = Convert.ToInt32(mnmx[1]);//
                        randomString = r_s.olustur(format_matrisi[i, 4], mn, mx); // deðerlere göre random string..
                        if (randomString.Length < boyut) // boþ kalan yerlere boþluk karakteri
                        {
                            int f = boyut - randomString.Length;
                            while (f > 0)
                            {
                                randomString += " ";
                                f--;
                            }
                        }
                        char[] c = randomString.ToCharArray(); // random string karakter dizisine çünkü Array sýnýfýný kullanarak çevrim yapacaz
                        b = Array.ConvertAll<char, byte>(c, Convert.ToByte); // karakter dizisi byte dizisine
                        fiSt.Write(b, 0, b.Length); // elde ettiðimiz byte dizisini dosyaya yaz
                    }
                    else // eðer integer varsa
                    {
                        string[] mnmx;
                        int mn, mx;
                        int randomSayi;
                        int boyut = Convert.ToInt16(format_matrisi[i, 2]);
                        mnmx = format_matrisi[i, 3].Split('-');
                        mn = Convert.ToInt32(mnmx[0]);
                        mx = Convert.ToInt32(mnmx[1]); // buraya kadar yukarýdakiyle ayný
                        randomSayi = rand.Next(mn, mx+1); // random sayý
                        byte[] b = new byte[boyut];

                        void* iptr = &randomSayi; // boþ bir pointera integer'ýn ramdeki baþlangýç adresi alýnýyor
                        byte* bP = (byte*)iptr; // bu pointer byte pointerýna çeviriliyor
                        int intFark = boyut - 4; // boþ kalacak alan bulunuyor
                        for (int p = 0; p < boyut - intFark; p++) // integer ram den okunarak byte dizisine alýnýyor
                        {
                            b[p] = (byte)(*bP);
                            bP++;
                        }
                        fiSt.Write(b, 0, b.Length); // oluþan dizi dosyaya yazýlýyor
                    }
                }
                kayit_say--; // azal ya kayýt
            }
        }
    }
}
