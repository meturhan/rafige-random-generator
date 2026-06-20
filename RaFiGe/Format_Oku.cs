using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

//Format oku classý format dosyasýný okumak için..

namespace RaFiGe
{
    class Format_Oku
    {
        public string[,] oku(string dosya_adi) // okuma fonksiyonumuz 
        {
            StreamReader ff_r = File.OpenText(dosya_adi);  // dosya açýlýyor
            string mm;
            int satir_sayisi = 0; // format dosyasýnda kaç satýr var
            while ((mm = ff_r.ReadLine()) != null) // dosya sonuna kadar
            {
                satir_sayisi++; //say
            }
            ff_r.Dispose(); // sen git bi hava al gel
            ff_r = File.OpenText(dosya_adi); // yeniden baþa dönsün
            string[,] format_matris = new string[satir_sayisi, 5]; // format file daki bilgileri tutan matris
            for (int i = 0; i < satir_sayisi; i++) // herbir field için
            {
                string[] gecici = new string[5]; // geçici string dosyadan okunan bilgileri matrise yazmak için adeta bir selpak gibi kullanýlýp atýlmýþtýr.
                ff_r.ReadLine().Split(',').CopyTo(gecici,0); // okunan satýr virgüllerden bölünüp geçiciye atýlýyor
                for (int j = 0; j < 5; j++) // geçicinin içindekiler muntazaman matrise
                {                    
                    format_matris[i, j] = gecici[j];
                }
            }
            for (int i = 0; i < satir_sayisi; i++) // format spec in yanlarýndaki týrnak iþaretleri kalksýn
            {
                if (format_matris[i, 4] != null)
                {
                    format_matris[i, 4] = format_matris[i, 4].Substring(1, format_matris[i, 4].Length - 2); // baþtan ve sondan bir karakter kýrp
                }
            }
            return format_matris; // geri dönüþ yanlýzca onadýr..
        }
    }
}
