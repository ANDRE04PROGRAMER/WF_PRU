using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WF_PRU
{
    internal class Nodo
    {
        private double sttr;
        private Nodo sgnt;
        private Nodo ant;

        public double Sttr { get => sttr; set => sttr = value; }
        internal Nodo Sgnt { get => sgnt; set => sgnt = value; }
        internal Nodo Ant { get => ant; set => ant = value; }
    }
}
