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
    public partial class Circuferencia : Form
    {
        public Circuferencia()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double pi, radio, area, longitud, volumen;

            pi = 3.14;

            radio = double.Parse(textBox1.Text);

            longitud = 2 * pi * radio;
            textBox2.Text = longitud.ToString();

            area = Math.Round(pi * Math.Pow(radio, 2), 2);
            textBox3.Text = area.ToString();

            volumen = Math.Round((4 / 3) * pi * Math.Pow(radio, 3), 2);
            textBox4.Text = volumen.ToString();
        }
    }
}
