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
    public partial class Num50ParesPositivosN : Form
    {
        public Num50ParesPositivosN()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int numero;

            int contador = 0, pares = 0, impares = 0, positivos = 0, negativos = 0;


            if (int.TryParse(textBox1.Text, out numero))
            {
                contador++;

                if (numero % 2 == 0)
                    pares++;
                else
                    impares++;

                if (numero > 0)
                    positivos++;
                else if (numero < 0)
                    negativos++;

                textBox1.Clear();
                textBox1.Focus();

                if (contador == 50)
                {

                    MessageBox.Show(
                        "Pares: " + pares +
                        "\nImpares: " + impares +
                        "\nPositivos: " + positivos +
                        "\nNegativos: " + negativos);
                    button1.Enabled = false;
                }
            }
            else
            {
                MessageBox.Show("Ingrese un número válido.");
            }
        }
    }
}

