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
    public partial class CalcularHipotenusa : Form
    {
        public CalcularHipotenusa()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double catetoa, catetob, hipotenusa;

            catetoa = double.Parse(textBox1.Text);
            catetob = double.Parse(textBox2.Text);

            hipotenusa = Math.Round(Math.Pow(Math.Pow(catetoa, 2) + Math.Pow(catetob, 2),0.5), 2);

            textBox3.Text = hipotenusa.ToString();
        }
        
        
    }
}
