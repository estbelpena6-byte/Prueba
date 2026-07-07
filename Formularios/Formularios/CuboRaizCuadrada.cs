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
    public partial class CuboRaizCuadrada : Form
    {
        int c = 0;
        public CuboRaizCuadrada()
        {
            InitializeComponent();
            label1.Text = "Cubo y Raíz Cuadrada";
            label2.Text = "PROCESO N° {0}";


        }

        private void button1_Click(object sender, EventArgs e)
        {
            double numero, c, raizcuadrada, cubo;
            c = 0;
            c = c++;
            label2.Text = string.Format("PROCESO N° {0}", c);
            numero = double.Parse(textBox2.Text);

            if (numero != 0)
            {
                cubo = Math.Pow(numero, 3);
                raizcuadrada = Math.Round(Math.Pow(numero, 0.5), 2);
                label3.Text = "El cubo es:" + cubo;
                label4.Text = "La raiz cuadrada es: " + raizcuadrada;
            }

        }
    }
}
