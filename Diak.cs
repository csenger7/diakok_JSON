using System;
using System.Collections.Generic;
using System.Text;

namespace diakok_JSON
{
    public class Nev
    {
        public string Keresztnev { get; set; }
        public string Vezeteknev { get; set; }

        public Nev(string keresztnev, string vezeteknev)
        {
            Keresztnev = keresztnev;
            Vezeteknev = vezeteknev;
        }
    }

    public class Diak
    {
        public Nev nev { get; set; }
        public int eletkor { get; set; }
        public string emailcim { get; set; }
        public int zsebpenz { get; set; }
        public string TelefonTipus { get; set; }

        public Diak(Nev nev, int eletkor, string emailcim, int zsebpenz, string telefonTipus)
        {
            this.nev = nev;
            this.eletkor = eletkor;
            this.emailcim = emailcim;
            this.zsebpenz = zsebpenz;
            this.TelefonTipus = telefonTipus;
        }
    }
}

