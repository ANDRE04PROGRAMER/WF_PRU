using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WF_PRU
{
    internal class Lista
    {
        private Nodo pri = new Nodo();
        private Nodo ulti = new Nodo();
        public Lista()
        {
            pri = null;
            ulti = null;
        }
        public void IInicio(double v)
        {
            Nodo n = new Nodo();
            n.Sttr = v;
            if (pri == null)
            {
                n.Sgnt = null;
                n.Ant = null;
                pri = n;
                ulti = n;
            }
            else
            {
                n.Sgnt = pri;
                n.Ant = null;
                pri.Ant = n;
                pri = n;
            }
        }
        public void IFinal(double v)
        {
            Nodo n = new Nodo();
            n.Sttr = v;
            if (ulti == null)
            {
                n.Sgnt = null;
                n.Ant = null;
                pri = n;
                ulti = n;
            }
            else
            {
                n.Sgnt = null;
                n.Ant = ulti;
                ulti.Sgnt = n;
                ulti = n;
            }
        }
        public void Listar(ListBox l)
        {
            Nodo n = pri;
            l.Items.Clear();
            while (n != null)
            {
                l.Items.Add(n.Sttr.ToString("F2"));
                n = n.Sgnt;
            }
        }
        public void Buscar(double v)
        {
            Nodo n = pri;
            while (n != null)
            {
                if (n.Sttr == v)
                {
                    MessageBox.Show($"Valor existe.\nValor: {v}"); return;
                }
                n = n.Sgnt;
            }
        }
        public void Modificar(double v1, double v2)
        {
            Nodo n = pri;
            while (n != null)
            {
                if (n.Sttr == v1)
                {
                    n.Sttr = v2;
                    MessageBox.Show("Modificado exitosamente."); return;
                }
                n = n.Sgnt;
            }
        }
        public void Eliminar(double v)
        {
            Nodo n = pri;
            Nodo ante = null;
            while (n != null)
            {
                if (n.Sttr == v)
                {
                    if (n == pri)
                    {
                        pri = pri.Sgnt;
                        pri.Ant.Sgnt = null;
                        pri.Ant = null;
                        MessageBox.Show("Eliminado exitosamente."); return;
                    }
                    else if (n == ulti)
                    {
                        ulti = ulti.Ant;
                        ulti.Sgnt.Ant = null;
                        ulti.Sgnt = null;
                        MessageBox.Show("Eliminado exitosamente."); return;
                    }
                    else
                    {
                        ante.Sgnt = n.Sgnt;
                        n.Sgnt.Ant = ante;
                        n.Sgnt = null;
                        n.Ant = null;
                        MessageBox.Show("Eliminado exitosamente."); return;
                    }
                }
                ante = n;
                n = n.Sgnt;
            }
        }
        public void Sort(ListBox l)
        {
            List<double> el = l.Items.Cast<object>().Select(x => Convert.ToDouble(x)).ToList();
            el.Sort();
            l.Items.Clear();
            foreach (double v in el)
            {
                l.Items.Add(v.ToString("F2"));
            }
        }
        public void Reverse(ListBox l)
        {
            List<double> el = l.Items.Cast<object>().Select(x => Convert.ToDouble(x)).ToList();
            el.Sort();
            el.Reverse();
            l.Items.Clear();
            foreach (double v in el)
            {
                l.Items.Add(v.ToString("F2"));
            }
        }
    }
}
