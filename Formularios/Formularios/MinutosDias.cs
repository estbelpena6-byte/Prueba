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
    public partial class MinutosDias : Form
    {
        public MinutosDias()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int tiempo, Horas, Minutos, Dias,x;
            tiempo = int.Parse(textBox1.Text);
            Minutos = 0; 
            Dias = 0;
            Horas = 0;
            
            

            if (tiempo >= 0)
            {
                Dias = (tiempo - (tiempo % 60)) / 1440;
                x = tiempo % 1440;
                Horas = (x - (x % 60)) / 60;
                Minutos = x % 60;
                textBox2.Text = Dias.ToString();
                textBox3.Text = Horas.ToString();
                textBox4.Text = Minutos.ToString();
            }
            else
            {
                MessageBox.Show("el tiempo no puede ser negativo");
            }
            
        }
    }
}
