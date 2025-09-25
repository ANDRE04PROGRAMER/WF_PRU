using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WF_PRU
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Lista l = new Lista();

        private void btnIInicio_Click(object sender, EventArgs e)
        {
            double valor;
            if (string.IsNullOrWhiteSpace(txtNuevo.Text))
            {
                MessageBox.Show("Llene el vacío."); return;
            }
            else if (!double.TryParse(txtNuevo.Text.Trim(), out valor) || valor < 0)
            {
                MessageBox.Show("Inserte un decimal positivo.");
            }
            else
            {
                string t = txtNuevo.Text.Trim();
                if (t.Contains("."))
                {
                    int pc = t.LastIndexOf(".");
                    if (t.Length - pc - 1 == 2)
                    {
                        t = t.Replace('.', ',');
                        l.IInicio(double.Parse(t));
                        txtNuevo.Clear();
                        txtNuevo.Focus();
                    }
                    else MessageBox.Show("Debe tener dos decimales.");
                }
                else if (t.Contains(","))
                {
                    int pc = t.LastIndexOf(",");
                    if (t.Length - pc - 1 == 2)
                    {
                        l.IInicio(double.Parse(t));
                        txtNuevo.Clear();
                        txtNuevo.Focus();
                    }
                    else MessageBox.Show("Debe tener dos decimales.");
                }
                else MessageBox.Show("Debe ser decimal.");
            }
        }

        private void btnIFinal_Click(object sender, EventArgs e)
        {
            double valor;
            if (string.IsNullOrWhiteSpace(txtNuevo.Text))
            {
                MessageBox.Show("Llene el vacío."); 
            }
            else if (!double.TryParse(txtNuevo.Text.Trim(), out valor) || valor < 0)
            {
                MessageBox.Show("Inserte un decimal positivo.");
            }
            else
            {
                string t = txtNuevo.Text.Trim();
                if (t.Contains("."))
                {
                    int pc = t.LastIndexOf(".");
                    if (t.Length - pc - 1 == 2)
                    {
                        t = t.Replace('.', ',');
                        l.IFinal(double.Parse(t));
                        txtNuevo.Clear();
                        txtNuevo.Focus();
                    }
                    else MessageBox.Show("Debe tener dos decimales.");
                }
                else if (t.Contains(","))
                {
                    int pc = t.LastIndexOf(",");
                    if (t.Length - pc - 1 == 2)
                    {
                        l.IFinal(double.Parse(t));
                        txtNuevo.Clear();
                        txtNuevo.Focus();
                    }
                    else MessageBox.Show("Debe tener dos decimales.");
                }
                else MessageBox.Show("Debe ser decimal.");
            }
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            lstbox.Items.Clear();
            l.Listar(lstbox);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNuevo.Text))
            {
                MessageBox.Show("Llene el vacío."); return;
            }
            double valor;
            if (!double.TryParse(txtNuevo.Text.Trim(), out valor) || valor < 0)
            {
                MessageBox.Show("Inserte un decimal positivo.");
            }
            else
            {
                string t = txtNuevo.Text;
                if (t.Contains("."))
                {
                    int pc = t.LastIndexOf(".");
                    if (t.Length - pc - 1 == 2)
                    {
                        l.Buscar(double.Parse(txtNuevo.Text));
                        txtNuevo.Clear();
                        txtNuevo.Focus();
                    }
                    else MessageBox.Show("Debe tener dos decimales.");
                }
                else MessageBox.Show("Debe ser decimal.");
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNuevo.Text) || string.IsNullOrWhiteSpace(txtModificar.Text))
            {
                MessageBox.Show("Llene el vacío."); return;
            }
            double valor1;
            double valor2;
            if (!double.TryParse(txtNuevo.Text.Trim(), out valor1) || valor1 < 0 || !double.TryParse(txtModificar.Text.Trim(), out valor2) || valor2 < 0)
            {
                MessageBox.Show("Inserte un decimal positivo.");
            }
            else
            {
                string t1 = txtNuevo.Text;
                string t2 = txtModificar.Text;
                if (t1.Contains(".") && t2.Contains("."))
                {
                    int pc1 = t1.LastIndexOf(".");
                    int pc2 = t2.LastIndexOf(".");
                    if (t1.Length - pc1 - 1 == 2 && t2.Length - pc2 - 1 == 2)
                    {
                        l.Modificar(double.Parse(txtNuevo.Text), double.Parse(txtModificar.Text));
                        txtNuevo.Clear();
                        txtNuevo.Focus();
                        txtModificar.Clear();
                        txtModificar.Focus();
                    }
                    else MessageBox.Show("Debe tener dos decimales.");
                }
                else MessageBox.Show("Debe ser decimal.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNuevo.Text))
            {
                MessageBox.Show("Llene el vacío."); return;
            }
            double valor;
            if (!double.TryParse(txtNuevo.Text.Trim(), out valor) || valor < 0)
            {
                MessageBox.Show("Inserte un decimal positivo.");
            }
            else
            {
                string t = txtNuevo.Text;
                if (t.Contains("."))
                {
                    int pc = t.LastIndexOf(".");
                    if (t.Length - pc - 1 == 2)
                    {
                        l.Eliminar(double.Parse(txtNuevo.Text));
                        txtNuevo.Clear();
                        txtNuevo.Focus();
                    }
                    else MessageBox.Show("Debe tener dos decimales.");
                }
                else MessageBox.Show("Debe ser decimal.");
            }
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            l.Sort(lstbox);
        }

        private void btnReverse_Click(object sender, EventArgs e)
        {
            l.Reverse(lstbox);
        }
    }
}
