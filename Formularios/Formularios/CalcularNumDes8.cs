using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Formularios.formularios
{
    public partial class CalcularNumDes8 : Form
    {
        public CalcularNumDes8()
        {
            InitializeComponent();
            label1.Text = "ingrese el numero que no sea inferio a 8:";
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out int numero))
            {
                if (numero < 8)
                {
                    label2.ForeColor = System.Drawing.Color.Red; // Cambia el texto a rojo para indicar error
                    label2.Text = "Error: El número ingresado es menor a 8.";

                }
                else
                {
                    int suma = 0;

                    for (int x = 8; x <= numero; x = x + 1)
                    {
                        suma += x;
                    }
                    label2.ForeColor = System.Drawing.Color.Black;
                    label2.Text = $"La suma de la serie de rango 8 hasta {numero},\ncon un incremento de 1 es: {suma}";
                }
            }
            else
            {

                MessageBox.Show("Por favor, introduce un número entero válido.", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Clear();
                textBox1.Focus();
            }
        }
    }
}
