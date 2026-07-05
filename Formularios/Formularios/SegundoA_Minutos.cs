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
    public partial class SegundosA_Minutos : Form
    {
        public SegundosA_Minutos()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int tiemposegundos, minutos, segundosrestantes;
            tiemposegundos = int.Parse(textBox1.Text);
            minutos = 0;
            segundosrestantes = 0;

            if (tiemposegundos < 60 && tiemposegundos > 0)
            {
                segundosrestantes = 60 - tiemposegundos;
                
            }
            else if (tiemposegundos >= 60)
            {
                minutos = (tiemposegundos - (tiemposegundos % 60)) / 60;

                segundosrestantes = tiemposegundos % 60;
                textBox2.Text = minutos.ToString();
                textBox3.Text = segundosrestantes.ToString();
            }
            else
            {
                MessageBox.Show("la cantidad de segundos debe ser un numero positivo");
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
