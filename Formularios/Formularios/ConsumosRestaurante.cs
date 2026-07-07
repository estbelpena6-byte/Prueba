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
    public partial class ConsumosRestaurante : Form
    {
        
        public ConsumosRestaurante()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double consumo, descuento, total, c;
            c = 1;
            total = 0;

            consumo = double.Parse(textBox1.Text);

            if (consumo > 130)
            {
                descuento = consumo * 0.15;
            }
            else
            {
                descuento = 0;
            }
           consumo = consumo - descuento;
           total = total + consumo;
           
           textBox2.Text = descuento.ToString();
           textBox3.Text = consumo.ToString();
           textBox4.Text = total.ToString();
        }
    }
}
