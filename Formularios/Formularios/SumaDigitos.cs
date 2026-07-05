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
    public partial class SumaDigitos : Form
    {
        public SumaDigitos()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int numero, suma, residuo;
            suma = 0;
            
            numero = int.Parse(textBox1.Text);

            do
            {
                residuo = numero % 10;
                suma = suma + residuo;
                numero = (numero - (numero % 10)) / 10;
                
            }
            while (numero != 0);
            {
               
                textBox2.Text = suma.ToString();
            }
        }
    }
}
