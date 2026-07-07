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
    public partial class compañiacajas : Form
    {
        double caja = 371.00;
        double totalEgresos = 0;
        int contadorGastos = 0;
        public compañiacajas()
        {
            InitializeComponent();
            label1.Text = $"Dinero en caja {caja: N2}";
            label2.Text = $"Gastos registrados: 0";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox1.Text, out double egreso))
            {
                if (egreso <= 0)
                {
                    MessageBox.Show("Por favor, ingrese un monto mayor a 0.", "Monto inválido");
                    return;
                }

                if (egreso > caja)
                {
                    MessageBox.Show("No puedes registrar un egreso mayor al dinero disponible en caja.", "Fondos Insuficientes");
                    return;
                }

                // 2. Aplicamos la lógica matemática limpia (sin desajustes de -1)
                contadorGastos++;
                totalEgresos += egreso;
                caja -= egreso; // Restamos directamente de la caja

                // 3. Actualizamos la interfaz gráfica
                label1.Text = $"Dinero en Caja: ${caja:N2}";
                label2.Text = $"Gastos registrados: {contadorGastos}\nTotal gastado hasta ahora: ${totalEgresos:N2}";

                // Limpiamos la caja de texto para el siguiente egreso
                textBox1.Clear();
                textBox1.Focus();
            }
            else
            {
                MessageBox.Show("Por favor, introduce un número válido para el egreso.", "Error de formato");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"--- BALANCE DE CIERRE ---\n\n" +
                        $"El total de egresos reales fue: ${totalEgresos:N2}\n" +
                        $"Lo sobrante neto en caja es: ${caja:N2}",
                        "Cierre de Caja Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Opcional: Desactivamos los controles para dar por terminado el proceso
            textBox1.Enabled = false;
            button1.Enabled = false;
            button2.Enabled = false;
        }
    }
}
