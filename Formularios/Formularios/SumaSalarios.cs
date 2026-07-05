using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Formularios.formularios
{
    public partial class SumaSalarios : Form
    {
        public SumaSalarios()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x, salario, horastrabajadas, tarifa, suma, numerotrabajadores;
            suma = 0;
            horastrabajadas = 0;
            tarifa = 0;
            numerotrabajadores = 0;
            salario = 0;

            numerotrabajadores = double.Parse(textBox1.Text);

            for (x = 1; x <= numerotrabajadores; x = x + 1)
            {
                horastrabajadas = double.Parse(textBox2.Text);
                Console.Write(" tarifa : ");
                tarifa = double.Parse(textBox3.Text);
                Console.WriteLine("");
                salario = horastrabajadas * tarifa;
                suma = suma + salario;
            }
            textBox4.Text = salario.ToString();
            textBox5.Text = suma.ToString();
        }
    }
}
