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
    public partial class SumaNumNaturales : Form
    {
        public SumaNumNaturales()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int x, numero, suma;
            numero = int.Parse(textBox1.Text);

            suma = 0;
            for (x = 1; x <= numero; x = x + 1)
            {
                suma = suma + x;
                
            }
            textBox2.Text = suma.ToString();
        }
    }
}
