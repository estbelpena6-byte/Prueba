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
    public partial class EcuacionesCuadraticas : Form
    {
        public EcuacionesCuadraticas()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            this.Text = "Soluciones de ecuaciones Cuadráticas";

            
            if (!double.TryParse(textBox1.Text, out double coefA) ||
                !double.TryParse(textBox2.Text, out double coefB) ||
                !double.TryParse(textBox3.Text, out double coefC))
            {
                MessageBox.Show("Por favor, introduce coeficientes numéricos válidos.", "Error de entrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            if (coefA == 0)
            {
                label1.Text = "Esta no es una ecuación cuadrática. El coeficiente 'a' debe ser diferente de 0.";
                return;
            }

            
            double disc = Math.Pow(coefB, 2) - 4 * coefA * coefC;

            
            if (disc > 0)
            {
                double s1 = Math.Round((-coefB + Math.Sqrt(disc)) / (2 * coefA), 2);
                double s2 = Math.Round((-coefB - Math.Sqrt(disc)) / (2 * coefA), 2);

                
                label1.Text = $"El discriminante es positivo y se han obtenido las siguientes soluciones:\nx1 = {s1}\nx2 = {s2}";
            }
            // Escenario B: Discriminante igual a Cero (Una única raíz real)
            else if (disc == 0)
            {
                double s3 = Math.Round((-coefB / (2 * coefA)), 2);

                MessageBox.Show($"El discriminante es 0. Se obtiene la siguiente solución única:\ns = {s3}", "Solución Única", MessageBoxButtons.OK, MessageBoxIcon.Information);
                label1.Text = $"Solución única: s = {s3}";
            }
            // Escenario C: Discriminante Negativo (Raíces complejas / imaginarias)
            else
            {
                double raizReal = Math.Round(-coefB / (2 * coefA), 3);
                // Usamos el valor absoluto de 'disc' con Math.Abs para calcular la parte imaginaria limpiamente
                double raizIma = Math.Round(Math.Sqrt(Math.Abs(disc)) / (2 * coefA), 4);

                MessageBox.Show($"El discriminante es negativo ({disc}). Se obtienen las siguientes raíces imaginarias:\n" +
                                $"x1 = {raizReal} + {raizIma}i\n" +
                                $"x2 = {raizReal} - {raizIma}i",
                                "Raíces Imaginarias", MessageBoxButtons.OK, MessageBoxIcon.Information);

                label1.Text = $"Raíces complejas obtenidas:\nx1 = {raizReal} + {raizIma}i\nx2 = {raizReal} - {raizIma}i";
            }
        }
    }
}
