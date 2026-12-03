using Byte_Squad_Bank.Modules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank
{
    internal class KontoBasen
    {


        public string Name { get; set; }
        public byte Valuta { get; set; }
        public decimal Balance { get; set; }

        public int NOTUSERID {  get; set; }

        public KontoBasen(string name, byte valuta, decimal balance, int notuserid)
        {
            Name = name;
            Valuta = valuta;
            Balance = balance;
            NOTUSERID = notuserid;
        }

        //public List<KontoBasen> KontoBases { get; set; } = new List<KontoBasen>();





    }
}
