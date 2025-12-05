using System;
using System.IO;
using System.Text;
using System.Numerics;

class Criptare
{
    static void Main(string[] args)
    {
        BigInteger cheie = -1;
        int contor_o = 0, contor_v = 0, contor_d = 0;
        string fisier_input = "fara_valoare";
        string fisier_output = "";

        for (int i = 0; i < args.Length; i++)
        {
            string a = args[i];

            if (a == "/?")
            {
                Console.WriteLine("/o: outputFileName	Numele fisierul de output.");
                Console.WriteLine("/k: key		Cheia de criptare in format hexazecimal.");
                Console.WriteLine("/d     Decripteaza fisierul in loc de criptare.");
                Console.WriteLine("/?     Afiseaza acest mesaj de ajutor.");
                Console.WriteLine("/v:	In fisierul criptat se va include un CRC care va permite verificarea integritatii datelor la decriptare.");
                return;
            }
            else if (a == "/d")
            {
                contor_d = 1;
            }
            else if (a == "/k")
            {
                i = i + 1;
                cheie = BigInteger.Parse(args[i], System.Globalization.NumberStyles.HexNumber);
            }
            else if (a == "/o")
            {
                i = i + 1;
                fisier_output = args[i];
                contor_o = contor_o + 1;
            }
            else if (a == "/v")
            {
                contor_v = contor_v + 1;
            }
            else
            {
                fisier_input = a;
            }
        }

        if (File.Exists("" + fisier_input) == false)
        {
            Console.WriteLine("Invalid parameter {0}", fisier_input);
            return;
        }
        else if (contor_d == 0)
        {
            if (cheie == -1)
            {
                Console.WriteLine("Nu ati introdus cheia de criptare!");
                return;
            }
            else if (contor_v == 0)
            {
                if (contor_o == 0)
                {
                    string text = File.ReadAllText(fisier_input);
                    BigInteger numar = BigInteger.Parse(text);
                    File.Move(fisier_input, "" + fisier_input + ".enc");
                    BigInteger text_criptat = 0;
                    int lungime_text = numar.ToString().Length;
                    int lungime_cheie = cheie.ToString().Length;
                    BigInteger cifra_cheie;
                    for (int i = 0; i < lungime_text; i++)
                    {
                        BigInteger cifra = (numar / BigInteger.Pow(10, lungime_text - i - 1)) % 10;
                        if (i < lungime_cheie)
                        {
                            cifra_cheie = (cheie / BigInteger.Pow(10, lungime_cheie - i - 1)) % 10;
                        }
                        else
                        {
                            cifra_cheie = cheie / BigInteger.Pow(10, (lungime_cheie - (i % lungime_cheie) - 1)) % 10;
                        }
                        if (cifra == cifra_cheie)
                        {
                            text_criptat = text_criptat * 10 + 0;
                        }
                        else
                        {
                            text_criptat = text_criptat * 10 + 1;
                        }
                    }
                    File.WriteAllText("" + fisier_input + ".enc", text_criptat.ToString());
                    Console.WriteLine("Operation completed successfully!");
                }
                else
                {
                    string text = File.ReadAllText(fisier_input);
                    BigInteger numar = BigInteger.Parse(text);
                    BigInteger text_criptat = 0;
                    int lungime_text = numar.ToString().Length;
                    int lungime_cheie = cheie.ToString().Length;
                    BigInteger cifra_cheie;
                    for (int i = 0; i < lungime_text; i++)
                    {
                        BigInteger cifra = (numar / BigInteger.Pow(10, lungime_text - i - 1)) % 10;
                        if (i < lungime_cheie)
                        {
                            cifra_cheie = (cheie / BigInteger.Pow(10, lungime_cheie - i - 1)) % 10;
                        }
                        else
                        {
                            cifra_cheie = cheie / BigInteger.Pow(10, (lungime_cheie - (i % lungime_cheie) - 1)) % 10;
                        }
                        if (cifra == cifra_cheie)
                        {
                            text_criptat = text_criptat * 10 + 0;
                        }
                        else
                        {
                            text_criptat = text_criptat * 10 + 1;
                        }
                    }
                    File.WriteAllText("" + fisier_output, text_criptat.ToString());
                    Console.WriteLine("Operation completed successfully!");
                }
            }
        }
        else
        {
            if (contor_o == 0)
            {
                string text = File.ReadAllText("" + fisier_input);
                BigInteger numar_criptat = BigInteger.Parse(text);
                BigInteger numar_decriptat = 0;
                int lungime_text = numar_criptat.ToString().Length;
                int lungime_cheie = cheie.ToString().Length;
                BigInteger cifra_cheie;
                for (int i = 0; i < lungime_text; i++)
                {
                    BigInteger cifra = (numar_criptat / BigInteger.Pow(10, lungime_text - i - 1)) % 10;
                    if (i < lungime_cheie)
                    {
                        cifra_cheie = (cheie / BigInteger.Pow(10, lungime_cheie - i - 1)) % 10;
                    }
                    else
                    {
                        cifra_cheie = cheie / BigInteger.Pow(10, (lungime_cheie - (i % lungime_cheie) - 1)) % 10;
                    }
                    if (cifra == cifra_cheie)
                    {
                        numar_decriptat = numar_decriptat * 10 + 0;
                    }
                    else
                    {
                        numar_decriptat = numar_decriptat * 10 + 1;
                    }
                }
                File.WriteAllText("" + fisier_input + ".exe", numar_decriptat.ToString());
                Console.WriteLine("Operation completed successfully!");
            }
            else
            {
                string text = File.ReadAllText("" + fisier_input);
                BigInteger numar_criptat = BigInteger.Parse(text);
                BigInteger numar_decriptat = 0;
                int lungime_text = numar_criptat.ToString().Length;
                int lungime_cheie = cheie.ToString().Length;
                BigInteger cifra_cheie;
                for (int i = 0; i < lungime_text; i++)
                {
                    BigInteger cifra = (numar_criptat / BigInteger.Pow(10, lungime_text - i - 1)) % 10;
                    if (i < lungime_cheie)
                    {
                        cifra_cheie = (cheie / BigInteger.Pow(10, lungime_cheie - i - 1)) % 10;
                    }
                    else
                    {
                        cifra_cheie = cheie / BigInteger.Pow(10, (lungime_cheie - (i % lungime_cheie) - 1)) % 10;
                    }
                    if (cifra == cifra_cheie)
                    {
                        numar_decriptat = numar_decriptat * 10 + 0;
                    }
                    else
                    {
                        numar_decriptat = numar_decriptat * 10 + 1;
                    }
                }
                File.WriteAllText("" + fisier_output, numar_decriptat.ToString());
                Console.WriteLine("Operation completed successfully!");
            }
        }
    }
}