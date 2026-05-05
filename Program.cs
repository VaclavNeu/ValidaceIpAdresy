using System;
using System.Net;
using System.Text.RegularExpressions;


namespace ValidaceIp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Zadej IP adresu/prefix");
            var input = Console.ReadLine();
           
            Match match = Regex.Match(input, @"^(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9])\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9]|0)\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9]|0)\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[0-9])(/(3[0-2]|[1-2][0-9]|[0-9]))$");
            if (match.Success)
            { 
                
                ZadaniAdresy(match.Value);

            }
            else 
                Console.WriteLine("Neni co porovnavat");
                Console.WriteLine("Program konci");

        }
        public static void ZadaniAdresy(string IpAdresa1)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine(IpAdresa1);
                Console.WriteLine("\nZadej IP adresu");
                var input2 = Console.ReadLine();
                Match match2 = Regex.Match(input2, @"^(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9])\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9]|0)\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9]|0)\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[0-9])$");

                if (string.IsNullOrWhiteSpace(input2))
                {
                    Console.WriteLine("Neplatna Ip adresa");
                    Console.WriteLine("Program konci");
                    Console.ReadLine();
                    return;
                }
                if (!match2.Success)
                {
                    Console.WriteLine("Zadal si prazdne pole");
                    Console.WriteLine("\nStiskni pro pokracovani");
                    Console.ReadLine();
                    continue;
                }

                StejnaSit(IpAdresa1, match2.Value);
                Console.WriteLine();

            }
        }
        public static bool StejnaSit(string SitSMaskou, string sitBezMasky)
        {
            string[] casti = SitSMaskou.Split('/');
            IPAddress ipAdresa1 = IPAddress.Parse(casti[0]);
            int maskBits = int.Parse(casti[1]);

            IPAddress ipAdresa2 = IPAddress.Parse(sitBezMasky);

            byte[] maskBytes = new byte[4];
            for(int i = 0; i < 4; i++)
            {
                if(maskBits >= 8)
                {
                    maskBytes[i] = 255;
                    maskBits -= 8;
                }
                else
                {
                    maskBytes[i] = (byte)(256 - Math.Pow(2, 8 - maskBits));
                    maskBits = 0;
                }
            }

            byte[] ip1Bytes = ipAdresa1.GetAddressBytes();
            byte[] ip2Bytes = ipAdresa2.GetAddressBytes();

            for(int i = 0; i < 4; i++)
            {
                if ((ip1Bytes[i] & maskBytes[i]) != (ip2Bytes[i] & maskBytes[i]))
                    {
                    Console.WriteLine("Adresy nejsou ve stejne siti");
                    Console.WriteLine("\nStiskni pro pokracovani");
                    return false;
                }
               
            }
            Console.WriteLine("Adresy jsou ve stejne siti");
            Console.WriteLine("\nStiskni pro pokracovani");
            Console.ReadLine();
            return true;
        }
    }
}
