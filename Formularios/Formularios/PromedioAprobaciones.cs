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
    public partial class PromedioAprobaciones : Form
    {
        public PromedioAprobaciones()
        {
            InitializeComponent();
        }

        double ca = 0;
        double cd = 0;
        double acumuladas = 0;
        double acumuladasApro = 0;
        double acumuladasDesapro = 0;

        private void button1_Click(object sender, EventArgs e)
        {
            double nota;

            if (double.TryParse(textBox3.Text, out nota))
            {
                if (nota >= 0 && nota <= 10.5)
                {
                    cd++;
                    acumuladasDesapro += nota;
                }
                else if (nota > 10.5 && nota <= 20)
                {
                    ca++;
                    acumuladasApro += nota;
                }
                else
                {
                    MessageBox.Show("La nota debe estar entre 0 y 20.");
                    return;
                }

                acumuladas += nota;

                textBox3.Clear();
                textBox3.Focus();
            }
            else
            {
                MessageBox.Show("Ingrese una nota válida.");
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            double total = ca + cd;

            double promedio = 0;
            double promedioAprobadas = 0;
            double promedioDesaprobadas = 0;

            if (total > 0)
                promedio = Math.Round(acumuladas / total, 1);

            if (ca > 0)
                promedioAprobadas = Math.Round(acumuladasApro / ca, 1);

            if (cd > 0)
                promedioDesaprobadas = Math.Round(acumuladasDesapro / cd, 1);

            label1.Text = ca.ToString();
            label2.Text = cd.ToString();
            label3.Text = promedioAprobadas.ToString();
            label4.Text = promedioDesaprobadas.ToString();
            label5.Text = promedio.ToString();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            {
                
                ca = 0;
                cd = 0;
                acumuladas = 0;
                acumuladasApro = 0;
                acumuladasDesapro = 0;

                textBox3.Clear();

                label1.Text = "";
                label2.Text = "";
                label3.Text = "";
                label4.Text = "";
                label5.Text = "";

                textBox3.Focus();
            }
        }
    }
    
}
