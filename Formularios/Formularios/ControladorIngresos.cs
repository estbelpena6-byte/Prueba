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
    public partial class ControladorIngresos : Form
    {
        public ControladorIngresos()
        {
            InitializeComponent();
            label6.Text = "Tienes, Que ser, Invitado, Para, Ingresar";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string c1, c2, c3, c4, c5;

            c1 = textBox1.Text;
            if (c1 != "Tienes")
            {
                label7.ForeColor = System.Drawing.Color.Red;
                label7.Text = "TE EQUIVOCASTE DE FIESTA";
            }
            else
            {
                c2 = textBox2.Text;
                if (c2 != "Que ser")
                {
                    label7.ForeColor = System.Drawing.Color.Red;
                    label7.Text = "TE EQUIVOCASTE DE FIESTA";
                }
                else
                {
                    c3 = textBox3.Text;
                    if (c3 != "Invitado")
                    {
                        label7.ForeColor = System.Drawing.Color.Red;
                        label7.Text = "TE EQUIVOCASTE DE FIESTA";
                    }
                    else
                    {
                        c4 = textBox4.Text;
                        if (c4 != "Para")
                        {
                            label7.ForeColor = System.Drawing.Color.Red;
                            label7.Text = "TE EQUIVOCASTE DE FIESTA";
                        }
                        else
                        {
                            c5 = textBox5.Text;
                            if (c5 != "Ingresar")
                            {
                                label7.ForeColor = System.Drawing.Color.Red;
                                label7.Text = "TE EQUIVOCASTE DE FIESTA";
                            }
                            else
                            {
                                label7.ForeColor = System.Drawing.Color.Green;
                                label7.Text = "Bienvenido a la fiesta";
                            }

                        }
                    }
                }
            }
        }
    }
}
