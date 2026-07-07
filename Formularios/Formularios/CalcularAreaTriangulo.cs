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
    public partial class CalcularAreaTriangulo : Form
    {
        public CalcularAreaTriangulo()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double ladoA, ladoB, ladoC, SP, areatriangulo;
            ladoA = double.Parse(textBox1.Text);
            ladoB = double.Parse(textBox2.Text);
            ladoC = double.Parse(textBox3.Text);

            SP = (ladoA + ladoB + ladoC) / 2;

            areatriangulo = Math.Sqrt(SP * (SP - ladoA) * (SP - ladoB) * (SP - ladoC));
            textBox4.Text = areatriangulo.ToString("N2");
        }
    }
}
