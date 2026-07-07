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
    public partial class CalculadoraBasica : Form
    {
        int c = 1;
        public CalculadoraBasica()
        {
            InitializeComponent();
            label1.Text = $"PROCESO N° {c}:";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Validamos que el usuario introduzca números reales en las cajas de texto
            if (double.TryParse(textBox1.Text, out double num1) &&
                double.TryParse(textBox2.Text, out double num2))
            {
                // Controlamos el peligro matemático: No se puede dividir entre 0
                if (num2 == 0)
                {
                    MessageBox.Show("El segundo número no puede ser 0 para la división.", "Error Matemático");
                    return;
                }

                // 2. Realizamos los cálculos exactos de tu código original
                double suma = num1 + num2;
                double resta = num1 - num2;
                double multiplicacion = num1 * num2;
                double division = Math.Round(num1 / num2, 2);

                // 3. Mostramos los resultados en la etiqueta usando saltos de línea (\n)
                label2.Text = $"Resultados del Proceso N° {c}:\n\n" +
                              $"La suma es: {suma}\n" +
                              $"La resta es: {resta}\n" +
                              $"La multiplicación es: {multiplicacion}\n" +
                              $"La división es: {division}";

                // 4. Avanzamos al siguiente proceso (Esto reemplaza al bucle do-while)
                c = c + 1;

                if (c <= 10)
                {
                    // Si aún no llega a 10, actualiza el título del proceso y limpia las cajas
                    label1.Text = $"PROCESO N° {c}:";
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox1.Focus();
                }
                else
                {
                    // Si ya procesó el décimo par, termina y bloquea el botón
                    label1.Text = "Procesos finalizados";
                    MessageBox.Show("Final del proceso. Se han calculado los 10 pares de números.", "¡Terminado!");

                    button1.Enabled = false; // Desactiva el botón para que no sigan ingresando datos
                    textBox1.Clear();
                    textBox2.Clear();
                }
            }
            else
            {
                MessageBox.Show("Por favor, introduce números válidos en ambos campos.", "Error de entrada");
            }
        }
    }
}
