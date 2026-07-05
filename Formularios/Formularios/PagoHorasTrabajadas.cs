using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace Formularios.formularios
{
    public partial class PagoHorasTrabajadas : Form
    {
        public PagoHorasTrabajadas()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double horasTrabajadas, tarifa, salario;

            horasTrabajadas = double.Parse(textBox3.Text);
            tarifa = double.Parse(textBox2.Text);
            {
                salario = horasTrabajadas * tarifa;
                textBox1.Text = salario.ToString();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
