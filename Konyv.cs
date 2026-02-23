using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace konyvek.json
{
    public class Konyv
    {
        public int azonosito { get; set; }
        public string nev { get; set; }
        public string szerzo { get; set; }
        public string mufaj { get; set; }
        public int oldalszam { get; set; }
        public int ar { get; set; }

        public override string ToString()
        {
            return $"{nev} - {szerzo} ({oldalszam} oldal) Ár: {ar} Ft";
        }
    }
}

