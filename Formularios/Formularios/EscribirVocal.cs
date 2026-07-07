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
    public partial class EscribirVocal : Form
    {
        public EscribirVocal()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            string caracter = textBox1.Text.Trim().ToLower();

            
            if (string.IsNullOrEmpty(caracter) || caracter.Length > 1)
            {
                MessageBox.Show("Por favor, introduce una sola letra.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Clear();
                textBox1.Focus();
                return;
            }

            
            if (caracter == "a" || caracter == "e" || caracter == "i" || caracter == "o" || caracter == "u")
            {
                
                textBox2.Text = "La primera vocal ingresada fue: " + caracter;

                MessageBox.Show($"¡Perfecto! Se detectó la vocal '{caracter}'.", "Proceso Terminado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                textBox1.Clear(); 
            }
            else
            {
                
                textBox2.Text = $"'{caracter}' no es vocal. Intenta de nuevo...";
                textBox1.Clear();
                textBox1.Focus();
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
