using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Formularios.formularios
{
    public partial class Calculadora2 : Form
    {
        
        public Calculadora2()
        {
            InitializeComponent();
            label1.Text = "PROCESO resultados:";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double num1, num2, c, suma, resta, multiplicacion, division;

            c = 0;
            c = c + 1;

            num1 = double.Parse(textBox1.Text);
            if (num1 != 0)
            {
                num2 = double.Parse(textBox2.Text);
                suma = num1 + num2;
                resta = num1 - num2;
                multiplicacion = num1 * num2;
                division = num1 / num2;
                label2.Text = "PROCESO resultados: \n" +
                    "Suma: " + suma + "\n" +
                    "Resta: " + resta + "\n" +
                    "Multiplicación: " + multiplicacion + "\n" +
                    "División: " + division;

            }
            else
            {
                MessageBox.Show("El primer número no puede ser cero.");
            }
        }
    }
}
