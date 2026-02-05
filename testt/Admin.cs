using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace testt
{
    public static class Admin
    {
        public static void SaveLoan(string zapis)
        {
          StreamWriter writer = new StreamWriter("posudbe.txt", true);
            writer.WriteLine(zapis);
            writer.Close();
        }
        public static List<string> SearchByPersonOrItem(string query)
        {
            List<string> rezultati = new List<string>();
            if (File.Exists("posudbe.txt"))
            {
                StreamReader reader = new StreamReader("loans.txt");
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split('|');
                    if ((parts[0].ToLower().Contains(query.ToLowerInvariant())) ||
                        (parts[1].ToLower().Contains(query.ToLowerInvariant())))
                    {
                        rezultati.Add(line);
                    }
                }
                reader.Close();
            }
            return rezultati;
        }
        public static List<string>GetReturnedStats()
        {
            List<string> rezultati = new List<string>();
            int vracenoCount = 0;
            int nijeVracenoCount = 0;

            if (File.Exists("posudbe.txt"))
            {
                StreamReader reader = new StreamReader("posudbe.txt");
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length >= 5)
                    {
                        if ( parts[4].Trim().ToLower() == "da")
                        {
                            vracenoCount++;
                        }
                        else
                        {
                            nijeVracenoCount++;
                        }
                    }
                }
                reader.Close();
            }
            return rezultati;
        }
        public static List<string> GetAllAsStrings()
        {
            List<string> loans = new List<string>();
            if (File.Exists("loans.txt"))
            {
                loans = File.ReadAllLines("loans.txt").ToList();
            }
            return loans;
        }

    }
}
