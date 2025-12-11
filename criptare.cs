using System;
using System.IO;

class Criptare
{
	static int FormatHexaValid(string hex)
	{
		if (hex.Length == 0 || hex.Length % 2 != 0)
		{
			return 0;
		}
		for (int i = 0; i < hex.Length; i++)
		{
			char c = hex[i];
			int valid = 0;
			if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'F') || (c >= 'a' && c <= 'f'))
			{
				valid = 1;
			}
			if (valid == 0)
			{
				return 0;
			}
		}
		return 1;
	}

	static int NumeFisierValid(string nume)
	{
		char[] caractereInterzise = "<>:/\\|?*".ToCharArray();
		string numeFisier = Path.GetFileName(nume);
		for (int i = 0; i < numeFisier.Length; i++)
		{
			for (int j = 0; j < caractereInterzise.Length; j++)
			{
				if (numeFisier[i] == caractereInterzise[j])
				{
					return 0;
				}
			}
		}
		return 1;
	}

	static string GenereazaNumeOutput(string input, int criptare_decriptare)
	{
		if (criptare_decriptare == 0)
		{
			return input + ".enc";
		}
		else
		{
			if (input.EndsWith(".enc"))
			{
				string faraDotEnc = input.Substring(0, input.Length - 4);
				if (faraDotEnc.Contains("."))
				{
					return faraDotEnc;
				}
				else
				{
					return input + ".dec";
				}
			}
			else
			{
				return input + ".dec";
			}
		}
	}

	static byte[] HexaLaBytes(string hex)
	{
		int lungime = hex.Length / 2;
		byte[] bytes = new byte[lungime];
		for (int i = 0; i < lungime; i++)
		{
			string douaCaractere = hex.Substring(i * 2, 2);
			bytes[i] = Convert.ToByte(douaCaractere, 16);
		}
		return bytes;
	}

	static byte[] XOR(byte[] date, byte[] cheie)
	{
		byte[] rezultat = new byte[date.Length];
		for (int i = 0; i < date.Length; i++)
		{
			int indexCheie = i % cheie.Length;
			rezultat[i] = (byte)(date[i] ^ cheie[indexCheie]);
		}
		return rezultat;
	}

	static byte[] CalculeazaCRC(byte[] date)
	{
		byte[] crc = new byte[4];
		for (int i = 0; i < date.Length; i++)
		{
			crc[i % 4] = (byte)(crc[i % 4] ^ date[i]);
		}
		return crc;
	}

	static int Cripteaza(string fisierInput, string fisierOutput, string cheie, int cuCRC)
	{
		try
		{
			byte[] dateOriginale = File.ReadAllBytes(fisierInput);
			byte[] cheieBytes = HexaLaBytes(cheie);
			byte[] dateCriptate = XOR(dateOriginale, cheieBytes);
			long lungime = dateOriginale.Length;
			FileStream fisier = new FileStream(fisierOutput, FileMode.Create);
			BinaryWriter writer = new BinaryWriter(fisier);
			writer.Write(lungime);
			writer.Write(dateCriptate);
			if (cuCRC == 1)
			{
				byte[] crc = CalculeazaCRC(dateOriginale);
				writer.Write(crc);
			}
			writer.Close();
			fs.Close();
			Console.WriteLine("Operation completed successfully!");
			return 1;
		}
		catch (Exception)
		{
			Console.WriteLine("Operation failed!");
			return 0;
		}
	}

	static int Decripteaza(string fisierInput, string fisierOutput, string cheie)
	{
		try
		{
			FileStream fs = new FileStream(fisierInput, FileMode.Open);
			BinaryReader reader = new BinaryReader(fs);
			long lungimeOriginala = reader.ReadInt64();
			long lungimeFisier = fs.Length;
			long lungimeDateCriptate = lungimeFisier - 8;
			int areCRC = 0;
			if (lungimeDateCriptate == lungimeOriginala + 4)
			{
				areCRC = 1;
				lungimeDateCriptate = lungimeOriginala;
			}
			else if (lungimeDateCriptate != lungimeOriginala)
			{
				Console.WriteLine("Invalid encryption");
				reader.Close();
				fs.Close();
				return 0;
			}
			byte[] dateCriptate = reader.ReadBytes((int)lungimeDateCriptate);
			byte[] crcSalvat = null;
			if (areCRC == 1)
			{
				crcSalvat = reader.ReadBytes(4);
			}
			reader.Close();
			fs.Close();
			byte[] cheieBytes = HexaLaBytes(cheie);
			byte[] dateDecriptate = XOR(dateCriptate, cheieBytes);
			if (areCRC == 1)
			{
				byte[] crcCalculat = CalculeazaCRC(dateDecriptate);
				int crcValid = 1;
				for (int i = 0; i < 4; i++)
				{
					if (crcSalvat[i] != crcCalculat[i])
					{
						crcValid = 0;
					}
				}
				if (crcValid == 0)
				{
					Console.WriteLine("Decrypted data validation failed");
					return 0;
				}
			}
			File.WriteAllBytes(fisierOutput, dateDecriptate);
			Console.WriteLine("Operation completed successfully!");
			return 1;
		}
		catch (Exception)
		{
			Console.WriteLine("Operation failed!");
			return 0;
		}
	}

	static void Main(string[] args)
	{
		string cheie = "";
		int contor_v = 0, contor_d = 0;
		string fisier_input = "";
		string fisier_output = "";
		for (int i = 0; i < args.Length; i++)
		{
			string a = args[i];
			if (a == "/?")
			{
				Console.WriteLine("HideAndSeek inputFileName /k:Key [/o:outputFileName] [/d] [/v] [/?]");
				Console.WriteLine();
				Console.WriteLine("inputFileName Numele fisierului de criptat/decriptat");
				Console.WriteLine("/k:Key Cheia de criptare in format hexazecimal");
				Console.WriteLine("/o:outputFileName Numele fisierului de output");
				Console.WriteLine("/d Decripteaza fisierul");
				Console.WriteLine("/v Include CRC pentru verificare (doar la criptare)");
				Console.WriteLine("/? Afiseaza acest mesaj");
				return;
			}
			else if (a == "/d")
			{
				contor_d = 1;
			}
			else if (a.StartsWith("/k:"))
			{
				cheie = a.Substring(3);
			}
			else if (a.StartsWith("/o:"))
			{
				fisier_output = a.Substring(3);
			}
			else if (a == "/v")
			{
				contor_v = 1;
			}
			else if (a.StartsWith("/"))
			{
				Console.WriteLine("Invalid parameter " + a);
				return;
			}
			else
			{
				fisier_input = a;
			}
		}
		if (contor_d == 1 && contor_v == 1)
		{
			Console.WriteLine("Invalid parameter /v");
			return;
		}
		if (fisier_input == "")
		{
			Console.WriteLine("Input file name not specified");
			return;
		}
		if (NumeFisierValid(fisier_input) == 0)
		{
			Console.WriteLine("Invalid file name " + fisier_input);
			return;
		}
		if (File.Exists(fisier_input) == false)
		{
			Console.WriteLine("File not found " + fisier_input);
			return;
		}
		if (cheie == "")
		{
			Console.WriteLine("Key not specified");
			return;
		}
		if (FormatHexaValid(cheie) == 0)
		{
			Console.WriteLine("Invalid key format");
			return;
		}
		if (fisier_output == "")
		{
			fisier_output = GenereazaNumeOutput(fisier_input, contor_d);
		}
		if (contor_d == 0)
		{
			Cripteaza(fisier_input, fisier_output, cheie, contor_v);
		}
		else
		{
			Decripteaza(fisier_input, fisier_output, cheie);
		}
	}
}