using Microsoft.Win32;
using System.Numerics;
using System.Windows;
using System.Windows.Data;

namespace Extensions
{
    public static class EMath
    {
        public static int Mod(int a, int m) => ((a % m) + m) % m;

        //public static long ModInverse(long a, long m)
        //{
        //    long g0 = a, g1 = m;
        //    long u0 = 1, u1 = 0;
        //    long v0 = 0, v1 = 1;

        //    while (g1 != 0)
        //    {
        //        long y = g0 / g1;

        //        (g0, g1) = (g1, g0 - y * g1);
        //        (u0, u1) = (u1, u0 - y * u1);
        //        (v0, v1) = (v1, v0 - y * v1);
        //    }

        //    if (g0 != 1)
        //        throw new Exception("a and m");

        //    long inversed = v0 % a;
        //    if (inversed < 0)
        //        inversed += a;

        //    return inversed;
        //}

        public static long ModInverse(long a, long m)
        {
            long g0 = a, g1 = m;
            long u0 = 1, u1 = 0;

            while (g1 != 0)
            {
                long q = g0 / g1;

                (g0, g1) = (g1, g0 - q * g1);
                (u0, u1) = (u1, u0 - q * u1);
            }

            if (g0 != 1)
                throw new Exception("Modular inverse doesn't exist");

            return ((u0 % m) + m) % m;
        }

        public static int Gcd(int a, int b)
        {
            while (b != 0)
                (a, b) = (b, a % b);

            return Math.Abs(a);
        }

        public static bool IsPrime(int a)
        {
            if (a <= 1) return false;
            if (a == 2) return true;
            if (a % 2 == 0) return false;

            for (int i = 3; i <= a / i; i += 2)
            {
                if (a % i == 0)
                    return false;
            }

            return true;
        }
    }

    public static class Encryptor
    {
        private const string Alphabet =
            "ABCDEFGHIJKLMNOPQRSTUVWXYZ" +
            "abcdefghijklmnopqrstuvwxyz" +
            "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ" +
            "абвгдеёжзийклмнопрстуфхцчшщъыьэюя" +
            "0123456789" +
            " .,!?;:-_()[]{}@#$%^&*+=\"'<>/\\|`~";

        private const int Offset = 2;

        public static int Encrypt(char ch, int ko, int n)
        {
            int toEnc = Alphabet.IndexOf(ch) + Offset;
            return (int)BigInteger.ModPow(toEnc, ko, n);
        }
            
        public static int[] Encrypt(string text, int ko, int n)
        {
            int[] enc = new int[text.Length];

            for (int i = 0; i < text.Length; i++)
                enc[i] = Encrypt(text[i], ko, n);

            return enc;
        }

        public static char Decrypt(int val, int kc, int n)
        {
            int toDec = (int)BigInteger.ModPow(val, kc, n);
            int index = toDec - Offset;

            if (index < 2 || index >= Alphabet.Length)
                return '?';

            return Alphabet[index];
        }
            

        public static string Decrypt(int[] text, int kc, int n)
        {
            string dec = "";

            for (int i = 0; i < text.Length; i++)
                dec += Decrypt(text[i], kc, n);

            return dec;
        }
    }

    public static class PrimeGenerator
    {
        private static readonly Random _random = new();

        public static (int, int) NextTwoNoRepeat(int min, int max)
        {
            int p = Next(min, max);
            int q = Next(min, max);

            while (q == p)
                q = Next(min, max);

            return (p, q);
        }

        public static int Next(int min, int max)
        {
            while (true)
            {
                int num = _random.Next(min, max + 1);
                if (EMath.IsPrime(num))
                    return num;
            }
        }
    }
}