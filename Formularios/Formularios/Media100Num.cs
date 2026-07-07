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
    public partial class Media100Num : Form
    {
        double suma = 0;
        int contador = 0;

        public Media100Num()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (double.TryParse(textBox1.Text, out double numero))
            {
                suma = suma + numero;
                contador = contador + 1;

                
                listBox1.Items.Add($"Número {contador}: {numero}");

                
                textBox1.Clear();
                textBox1.Focus();

                this.Text = $"Números ingresados: {contador}";
            }
            else
            {
                MessageBox.Show("Por favor, introduce un número válido.", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Clear();
                textBox1.Focus();
            }
        }

        
        private void button2_Click(object sender, EventArgs e)
        {
            
            if (contador > 0)
            {
                
                double media = Math.Round(suma / contador, 2);
                textBox2.Text = media.ToString();

                MessageBox.Show($"¡Media calculada con éxito en base a {contador} números!", "Cálculo Terminado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                suma = 0;
                contador = 0;
                this.Text = "Menu";
                listBox1.Items.Clear();
            }
            else
            {
                MessageBox.Show("Primero debes agregar al menos un número.", "Lista vacía", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
