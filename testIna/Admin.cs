using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace testIna
{

    public class Admin
    {
        static string putanja = "students.txt";
        public static void SaveStudent(string s)
        {
            StreamWriter sw = new StreamWriter(putanja, true);
            sw.WriteLine(s);
            sw.Close();
        }
        public static List<string> GetAllAsStrings()
        {
            List<string> studenti = new List<string>();
            if (File.Exists(putanja))
            {
                StreamReader sr = new StreamReader(putanja);
                string linija;
                while ((linija = sr.ReadLine()) != null)
                {
                    studenti.Add(linija);
                }
                sr.Close();


            }
            return studenti;

        }
        public static List<Student> LoadStudents()
        {
            List<Student> lista = new List<Student>();
            foreach (string s in GetAllAsStrings())
            {
                string[] dijelovi = s.Split(',');
                Student student = new Student
                {
                    Ime = dijelovi[0],
                    Prezime = dijelovi[1],
                    Razred = dijelovi[2],
                    DatumRodenja = DateTime.Parse(dijelovi[3]),
                    Izostanci = int.Parse(dijelovi[4]),
                    Opravdno = bool.Parse(dijelovi[5])
                };

            }
            return lista;
        }
        public static List<string> SearchByName(string upit)
        {
            List<string> rezultati = new List<string>();
            foreach (string s in GetAllAsStrings())
            {
                string[] dijelovi = s.Split(',');
                if (dijelovi[0].Contains(upit) || dijelovi[1].Contains(upit))
                {
                    rezultati.Add(s);
                }
            }
            return rezultati;
        }

        public static List<string> GetCountByClass()
        {
            Dictionary<string, int> stats = new Dictionary<string, int>();
            foreach (Student s in LoadStudents())
            {
                if (!stats.ContainsKey(s.Razred))
                    stats[s.Razred] = 0;
                stats[s.Razred]++;


            }
            List<string> rezultati = new List<string>();
            foreach (var par in stats)
            {
                rezultati.Add(par.Key + ": " + par.Value);
            }
            return rezultati;

        }
    }
}

