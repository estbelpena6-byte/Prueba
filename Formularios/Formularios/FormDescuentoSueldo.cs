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
    public partial class FormDescuentoSueldo : Form
    {
        public FormDescuentoSueldo()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double sueldo, sueldoNeto, descuento;

            sueldo = double.Parse(textBox1.Text);
            sueldoNeto = 0; 
            descuento = 0;

            if (sueldo <= 1000 && sueldo >= 0)
            {
                descuento = sueldo * 0.1; 
                sueldoNeto = sueldo - descuento;
               
            }
            else if (sueldo <= 2000 && sueldo >= 0)
            {
                descuento = (sueldo - 1000) * 0.05 + (1000 * 0.1);
                sueldoNeto = sueldo - descuento;
            }
            textBox2.Text = sueldoNeto.ToString();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
