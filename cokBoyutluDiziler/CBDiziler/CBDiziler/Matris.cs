using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CBDiziler
{
    internal class Matris
    {

        /// <summary>
        /// 2 boyutlu bir matris oluşturur.
        /// </summary>
        /// <param name="satir">Satır sayısı</param>
        /// <param name="sutun">Sütun sayısı</param>
        /// <param name="min">Minimum değer</param>
        /// <param name="maks">Maksimum değer</param>
        /// <returns>X matrisidir</returns>
        public static int[,] olustur(int satir = 3, int sutun = 3, int min = 1, int maks = 9) {

            int[,] X = new int[satir, sutun];
            for (int i = 0; i < satir; i++) {
                for (int j = 0; j < sutun; j++)
                {
                    X[i,j] = new Random().Next(min, maks);
                }
            }
            return X;
        }

        /// <summary>
        /// Sıfır matris oluşturur.
        /// </summary>
        /// <param name="satir">Satır</param>
        /// <param name="sutun">Sütun</param>
        /// <returns>Sıfır matrisidir</returns>
        public static int[,] sifirMatrisOlustur(int satir = 3,int sutun = 3) {
            return olustur(satir,sutun,0,0);
        }

        /// <summary>
        /// Birlerden oluşan bir matris oluşturur.
        /// </summary>
        /// <param name="satir">Satır</param>
        /// <param name="sutun">Sütun</param>
        /// <returns>Birler matrisidir</returns>
        public static int[,] birlerMatrisiOlustur(int satir = 3, int sutun = 3)
        {
            return olustur(satir, sutun, 1, 1);
        }

        /// <summary>
        /// Koşegen matris oluşturur.
        /// </summary>
        /// <param name="boyut">Satır ve sütun sayısı</param>
        /// <param name="min">Minimum değer</param>
        /// <param name="maks">Maksimum değer</param>
        /// <returns>Koşegen matrisidir</returns>
        public static int[,] kosegenMatrisOlustur(int boyut = 3,int min = 1, int maks = 9)
        {
            int[,] X = sifirMatrisOlustur(boyut,boyut);
            for (int i = 0; i < boyut;i++) {
                X[i,i] = new Random().Next(min, maks);
            }
            return X;
        }

        /// <summary>
        /// Parametre olarak aldığı matrisi ekrana yazar..
        /// </summary>
        /// <param name="X"></param>
        public static void matrisYazdir(int[,] X) {

            for (int i = 0; i < X.GetLength(0); i++)
            {
                for (int j = 0; j < X.GetLength(1); j++)
                {
                    Console.Write("{0,3}", X[i, j]);
                }
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Parametre olarak aldığı diziyi yazdırır.
        /// </summary>
        /// <param name="D">Verilen dizi</param>
        public static void tekBoyutMatrisYazdir(int[] D)  {
            for (int i = 0; i < D.Length; i++)
                Console.Write("{0,3}", D[i]);
        }

        /// <summary>
        /// Skaler matris oluşturur.
        /// </summary>
        /// <param name="boyut">Satır be sütun</param>
        /// <param name="skaler">Koşegen üstündeki değer</param>
        /// <returns>Skaler matristir.</returns>
        public static int[,] skalerMatrisOlustur(int boyut = 3, int skaler = 3) {
            return kosegenMatrisOlustur(boyut, skaler, skaler);
        }

        /// <summary>
        /// Kare matris kontrolü yapar.
        /// </summary>
        /// <param name="X">Verilen matris</param>
        /// <returns>Sonuç</returns>
        public static bool kareMatrisMi(int[,] X) { 
        return X.GetLength(0) == X.GetLength(1) ? true : false;
        }

        /// <summary>
        /// Birim matris oluşturur.
        /// </summary>
        /// <param name="boyut">Birdir</param>
        /// <returns>Birim matristir.</returns>
        public static int[,] birimMatrisOlustur(int boyut = 3) {
            return skalerMatrisOlustur(boyut, 1);
        }

        /// <summary>
        /// Birim matris kontrolü yapar.
        /// </summary>
        /// <param name="X">Verilen matris</param>
        /// <returns>Sonuç</returns>
        public static bool birimMatrisMi(int[,] X) {
            bool s = true;
            for (int i = 0; (i < X.GetLength(0) && s == true); i++) {
                for (int j = 0; j < X.GetLength(1); j++){
                    //diyagonal elemanlar dışı 0 mı?
                    if (X[i, j] != 0 && i != j)
                    {
                        s = false;
                        break;
                    }
                    //diyagonal elemanlar 1 mi?
                    else {
                        if (X[i,i]!=1 && i==j)
                        {
                            s = false;
                            break;
                        }
                    }
                }
            }
            return s;
        }

        /// <summary>
        /// Diyagonal elemanların listesini bir dizi olarak döner.
        /// </summary>
        /// <param name="X">Verilen matris</param>
        /// <returns>Diyagonal elemanların listesi</returns>
        public static int[] diyagonalElemanlarinListesi(int[,] X)
        {
            if (kareMatrisMi(X))
            {
                int[] D = new int[X.GetLength(0)];
                for (int i = 0; i < X.GetLength(0); i++)
                    D[i] = X[i, i];
                return D;
            }
            else {
                Console.WriteLine("Lütfen kare matris veriniz.");
                return new int[1];
            }
        }

        /// <summary>
        /// Verilen matrisin izini bulur. (Trace)
        /// </summary>
        /// <param name="X">Verilen matris</param>
        /// <param name="D">Verilen matrisin diyagonel elemanlarını içeren dizi</param>
        /// <returns>Trace değeridir</returns>
        public static int matrisinIzi(int[,] X) {
            int s = 0;
            int[] D = diyagonalElemanlarinListesi(X);
            for (int i = 0; i < D.Length; i++)
                s += D[i];
            return s;
        }

        /// <summary>
        /// Verilen matrisin transpozunu oluşturur.
        /// </summary>
        /// <param name="X">Verilen matris</param>
        /// <returns>Transpoz sonucu</returns>
        public static int[,] matrisTranspoz(int[,] X)
        {
            int[,] T = new int [X.GetLength(1),X.GetLength(0)];
            for (int i = 0; i < T.GetLength(0); i++) {
                for (int j = 0; j < T.GetLength(1); j++) {
                    T[i,j] = X[j,i];
                }
            }
            return T;
        }

        /// <summary>
        /// Verilen matris yeni satır ve sütun değerlerine göre tekrar şekillendirilir.
        /// </summary>
        /// <param name="X">Verilen matris</param>
        /// <param name="yeniSatir">Yeni satır sayısı</param>
        /// <param name="yeniSutun">Yeni sütun sayısı</param>
        /// <returns>Oluşturulan matristir.</returns>
        public static int[,] yenidenSekillendir(int[,] X, int yeniSatir, int yeniSutun) {
            int[] D = new int[X.Length];
            int sayac = 0;
            int[,] Y = new int[yeniSatir, yeniSutun];
            if (X.Length == yeniSatir * yeniSutun)
            {
                for (int i = 0; i < X.GetLength(0); i++)
                {
                    for (int j = 0; j < X.GetLength(1); j++)
                    {
                        D[sayac] = X[i, j];
                        sayac++;
                    }
                }
                sayac = 0;
                for (int i = 0; i < Y.GetLength(0); i++)
                {
                    for (int j = 0; j < Y.GetLength(1); j++)
                    {
                        Y[i, j] = D[sayac];
                        sayac++;
                    }
                }
                return Y;
            }
            else {
                Console.WriteLine("Verilen matris ile oluşturulmak istenen matrisin eleman sayısı uyuşmuyor!");
                return new int[1, 1];
            }
        }

        /// <summary>
        /// İki matrisi karşılaştırıp eşitlik kontrolü yapar.
        /// </summary>
        /// <param name="X">Verilen matris</param>
        /// <param name="Y">Verilen matris</param>
        /// <returns>Sonuç değeri</returns>
        public static bool esitMi(int[,] X, int[,] Y) {
            bool s = true;
            if (X.GetLength(0) == Y.GetLength(0) && X.GetLength(1) == Y.GetLength(1)) {
                for (int i = 0; i < X.GetLength(0); i++)
                    for (int j = 0; j < X.GetLength(1); j++)
                        if (X[i, j] != Y[i, j])
                        {
                            s = false;
                            break;
                        }
            }
            else {
                s = false;
            }
            return s;
        }

        /// <summary>
        /// Verilen string ifadesini hata şeklinde yazdırır.
        /// </summary>
        /// <param name="m">Hata mesajı</param>
        public static void hataYazdir(string m) {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\a\n{0}\n\a", m);
            Console.ResetColor();
        }

        /// <summary>
        /// Determinant hesaplar.
        /// </summary>
        /// <param name="X">Verilen matris</param>
        /// <returns>Determinant değeri</returns>
        public static int determinantHesapla(int[,] X) {
            int d = -1;
            if (kareMatrisMi(X)) {
                if (X.Length == 4)
                {
                    d = X[0, 0] * X[1, 1] - X[0, 1] * X[1, 0];
                }
                else if (X.Length == 9)
                {
                    d = X[0, 0] * (X[1, 1] * X[2, 2] - X[1, 2] * X[2, 1]) -
                        X[0, 1] * (X[1, 0] * X[2, 2] - X[2, 0] * X[1, 2]) +
                        X[0, 2] * (X[1, 0] * X[2, 1] - X[1, 1] * X[2, 0]);
                }
                else
                    hataYazdir("Tanımlı bir boyuta sahip matris verilemli!");
                return d;
            }
            else
            {
                hataYazdir("Parametre olarak kare matris verilmeli!");
                return d;
            }
        }

        /// <summary>
        /// Skaler bir değer ile matrisi çarpar.
        /// </summary>
        /// <param name="X">Verilen matris</param>
        /// <param name="c">Skaler değer</param>
        /// <returns>Sonuç matrisidir</returns>
        public static int[,] skalerCarp(int[,] X, int c)
        {
            for (int i = 0; i < X.GetLength(0); i++)
                for(int j = 0; j < X.GetLength(1); j++)
                    X[i,j] = c * X[i,j];
            return X;

        }

        /// <summary>
        /// Verilen matrisin elemanları toplamını hesaplar.
        /// </summary>
        /// <param name="X">Verilen matris</param>
        /// <returns>Toplam değeri</returns>
        public static int elemanlarToplami(int[,] X) {
            int t = 0;
            for (int i = 0; i < X.GetLength(0); i++)
                for (int j = 0; j < X.GetLength(1); j++)
                    t += X[i,j];
            return t;
        }

        /// <summary>
        /// Simetrik matris oluşturur.
        /// </summary>
        /// <param name="boyut">Matrisin boyut değeridir</param>
        /// <param name="min">Elemanların minimum değeridir</param>
        /// <param name="maks">Elemanların maksimum değeridir</param>
        /// <returns>Oluşan matristir.</returns>
        public static int[,] simetrikMatrisOlustur(int boyut = 3, int min = 1, int maks = 9)
        {
            int[,] X = Matris.kosegenMatrisOlustur(boyut, min, maks);
            for (int i = 0; i < X.GetLength(0); i++)
                for (int j = 0; j < i-1; j++)
                {
                    X[i, j] = new Random().Next(min, maks);
                    X[j, i] = X[i, j];
                }
            return X;
        }

        /// <summary>
        /// Matrisin simetrikliğini kontrol eder.
        /// </summary>
        /// <param name="X">Kontrol edilecek matris</param>
        /// <returns>Sonuç değeridir</returns>
        public static bool simetrikMi(int[,] X) {
            int[,] Y = matrisTranspoz(X);
            return esitMi(X,Y);
        }

        /// <summary>
        /// Köşegen matris kontrolü yapar.
        /// </summary>
        /// <param name="X">Verilen matris</param>
        /// <returns>Sonuç</returns>
        public static bool kosegenMatrisMi(int[,] X) {
            bool s = true;
            if (kareMatrisMi(X))
            {
                for(int i = 0; i < X.GetLength(0); i++)
                    for (int j = 0; j < X.GetLength(1); j++)
                        if (!(X[i,j] == 0))
                        {
                            if (i!=j)
                            {
                                s = false;
                                break;
                            }
                        }
            }
            else {
                hataYazdir("Kare matris değil!");
                s = false;
            }
            return s;
        }

        /// <summary>
        /// Üst üçgensel matris oluşturur.
        /// </summary>
        /// <param name="boyut">Matris boyutudur</param>
        /// <param name="min">Matris elemanlarının minimum değeri</param>
        /// <param name="maks">Matris elemanlarının maksimum değeri</param>
        /// <returns>Oluşturulan matristir</returns>
        public static int[,] ustUcgenMatrisOlustur(int boyut = 3, int min = 1, int maks = 9)
        {
            int[,] X = kosegenMatrisOlustur(boyut, min, maks);
            for (int i = 0; i < X.GetLength(0); i++)
                for (int j = i; j < X.GetLength(1); j++)
                    X[i, j] = new Random().Next(min, maks);
            return X;
        }

        /// <summary>
        /// Alt üçgensel matris oluşturur.
        /// </summary>
        /// <param name="boyut">Matris boyutudur.</param>
        /// <param name="min">Matris elemanlarının minimum değeri</param>
        /// <param name="maks">Matris elemanlarının maksimum değeri</param>
        /// <returns>Oluşturulan matristir.</returns>
        public static int[,] altUcgenselMatrisOlustur(int boyut = 3, int min = 1, int maks = 9)
        {
            int[,] X = kosegenMatrisOlustur(boyut,min,maks);
            for (int i = 0; i < X.GetLength(0); i++)
                for (int j = 0; j <= i; j++)
                    X[i, j] = new Random().Next(min, maks);
            return X;
        }

        /// <summary>
        /// Verilen matris üst üçgensel mi kontrolü yapar.
        /// </summary>
        /// <param name="X">Verilen matris</param>
        /// <returns>Sonuç</returns>
        public static bool ustUcgenMi(int[,] X) {
            bool s = true;
            for (int i = 0; i < X.GetLength(0); i++)
                for (int j = 0; j <= i - 1; j++)
                    if (!(X[i, j] == 0))
                    {
                        s = false;
                        break;
                    }
            return s;

        }

        /// <summary>
        /// Verilen matris lat üçgensel mi kontorlü yapar.
        /// </summary>
        /// <param name="X">Verilen matris</param>
        /// <returns>Sonuç</returns>
        public static bool altUcgenMi(int[,] X) {
            bool s = true;
            for (int i = 0; i < X.GetLength(0); i++)
                for (int j = i+1; j < X.GetLength(1); j++)
                    if (!(X[i, j] == 0))
                    {
                        s = false;
                        break;
                    }
            return s;
        }
    }
}
