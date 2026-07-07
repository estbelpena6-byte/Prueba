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
    public partial class Suma20_400 : Form
    {
        public Suma20_400()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            int suma = 0;

            long producto = 1;

            
            for (int x = 20; x <= 30; x = x + 2)
            {
                
                listBox1.Items.Add(x);

                suma = suma + x;
                producto = producto * x;
            }

            
            label1.Text = "La suma es: " + suma;
            label2.Text = "El producto es: " + producto.ToString("N0");
        }
    }
    
}
