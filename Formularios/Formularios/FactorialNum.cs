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
    public partial class FactorialNum : Form
    {
        public FactorialNum()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FactorialNum_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int numero, factorial, i;
            
            numero = int.Parse(textBox1.Text);
            factorial = 1;

            for (i = 1; i <= numero; i++) { 
                factorial = factorial * i; //factorial *= 1
            }
            textBox2.Text = numero.ToString();
            textBox3.Text = factorial.ToString();

        }
    }
}
