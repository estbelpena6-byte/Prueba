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
    public partial class BuscarFraccionaria : Form
    {
        public BuscarFraccionaria()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double numero, pf;
            
            numero = double.Parse(textBox1.Text);
            pf = Math.Truncate(numero);
            if (numero == pf)
                MessageBox.Show("no tiene parte fraccionaria");
            else
                MessageBox.Show("tiene parte fraccionaria");
        }
    }
}
