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
    public partial class ClasificaciónDeporte : Form
    {
        int vole = 0;
        int basq = 0;
        int fut = 0;
        int aje = 0;
        int c = 1;
        public ClasificaciónDeporte()
        {
            InitializeComponent();
            label5.Text = "LOS DEPORTES HA INGRESAR PUEDEN SER FUTBOL, VOLIBOL BASQUEBALL, AJEDREZ";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string deporte;

            c = c + 1;

            deporte = (textBox1.Text);

            if (deporte == "voleibol")
            {
                vole = vole + 1;
            }
            else if (deporte == "basquetball" || deporte == "basquet")
            {
                basq = basq + 1;
            }
            else if (deporte == "futbol")
            {
                fut = fut + 1;
            }
            else if (deporte == "ajedrez")
            {
                aje = aje + 1;
            }
            else
            {
                MessageBox.Show("El deporte ingresado no es válido. Intente de nuevo.", "Error");
                textBox1.Clear();
                textBox1.Focus();
                return;
            }
            if (c <= 10)
            {
                label1.Text = $"Cantidad de Voleibol: {vole} ";
                label2.Text = $"Cantidad de basquetball: {basq} ";
                label3.Text = $"Cantidad de futbol: {fut} ";
                label4.Text = $"Cantidad de ajedrez: {aje} ";
                c++;

                if (c <= 10)
                {
                    label5.Text = $"INGRESE UN DEPORTE: FUTBOL, VOLEIBOL, BASQUETBALL o AJEDREZ\n(Evaluando persona {c} de 10)";
                    textBox1.Clear();
                    textBox1.Focus();
                }
                else
                {
                    label5.Text = "Encuesta de deportes finalizada.";
                    MessageBox.Show("Se han registrado las 10 respuestas de forma exitosa.", "Fin del proceso");

                    
                    button1.Enabled = false;
                    textBox1.Enabled = false;
                }
            }
        }
        
    }
}
