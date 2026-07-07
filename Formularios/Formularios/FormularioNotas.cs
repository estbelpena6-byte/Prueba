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
    public partial class FormularioNotas : Form
    {
        public FormularioNotas()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double nota1, nota2, promedio;
            
            nota1 = double.Parse(textBox1.Text);
           
            
            nota2 = double.Parse(textBox2.Text);
            
            promedio = (nota1 + nota2) / 2;
            if (nota1 >= 0 && nota1 <= 20 && nota2 >= 0 && nota2 <= 20)
            {

                if (promedio >= 10.5 && promedio <= 20)
                {

                    label1.Text = $"Promedio: {promedio}\n aprobado."; 
                }
                else
                {
                   
                    label1.Text = $"Promedio: {promedio}\n desaprobado.";

                }
            }
        }
    }
}
