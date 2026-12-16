using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace olimpiada_jud_2018
{
    public static class Date
    {
        public static void Citeste(List<Utilizator> utilizatori , List<Item> itemi, List<string> erori)
        {
            if (!File.Exists(Path.Combine(Application.StartupPath, "date.txt"))) 
            {
                MessageBox.Show("Fisierul date.txt nu este atasaj proiectului!");
                return;
            }

            var reader = new StreamReader(Path.Combine(Application.StartupPath, "date.txt"));

            string linie = reader.ReadLine();
            int rand = 1;
            while((linie = reader.ReadLine().Trim()) != "Itemi:")
            {
                string[] date = linie.Split(';');

                if(date.Length != 4)
                {
                    erori.Add("Linia " + rand + " nu a putut fi citita!");
                    continue;
                }
                utilizatori.Add(new Utilizator(rand++, date[0], date[1], date[2], date[3]));
            }

            rand = 1;
            while((linie = reader.ReadLine().Trim()) != "Evaluari:")
            {
                string[] date = linie.Split(';');

                if(date.Length != 7)
                {
                    erori.Add("Linia " + rand + " la itemi nu a putut fi citita!");
                    continue;
                }
                
                itemi.Add(new Item(rand++, Int32.Parse(date[0]), date[1], date[2], date[3], date[4], date[5], date[6]));
            }
        }
    }
}
