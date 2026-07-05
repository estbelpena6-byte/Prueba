using Formularios.formularios;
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
    public partial class FormHorasExtras : Form
    {
        public FormHorasExtras()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double HorasTrabajadas, Tarifa, Salarios, HorasExtras, TarifaExtra;

            HorasTrabajadas = double.Parse(textBox1.Text);
            Tarifa = double.Parse(textBox2.Text);

            if (HorasTrabajadas <= 40 && HorasTrabajadas >= 0)
            {
               Salarios = HorasTrabajadas * Tarifa;
            }
            else if(HorasTrabajadas > 40)
            {
                HorasExtras = HorasTrabajadas - 40;
                TarifaExtra = Tarifa + 0.5 * Tarifa;
                Salarios = HorasExtras * TarifaExtra + 40 * Tarifa;
            }
            else
            {
                MessageBox.Show("Ingrese un valor valido");
                Salarios = 0;
            }

            textBox3.Text = Salarios.ToString();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
