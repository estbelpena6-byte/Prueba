using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Formularios
{
    public partial class FormDescuentoBasico : Form
    {
        public FormDescuentoBasico()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double Monto, Descuento;
            Descuento = 0;

            Monto = double.Parse(textBox1.Text);

            if (Monto > 100)
            {
                Descuento = Monto * 0.1;
                
            }
            else if (Monto <= 100 && Monto > 0)
            {
                Descuento = Monto * 0.2;          
            }
            else
            {
                MessageBox.Show("error el monto no puede ser negativo");
            }
            

            textBox2.Text = Descuento.ToString();
        }
    }
}
