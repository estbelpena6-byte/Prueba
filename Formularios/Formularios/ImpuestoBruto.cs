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
    public partial class ImpuestoBruto : Form
    {
        public ImpuestoBruto()
        {
            InitializeComponent();
        }

        
         private void button1_Click(object sender, EventArgs e)
        {
            double precio, numeroarticulos, precioventa, descuento, preciobruto, iva, totalpagar;
                    precio = double.Parse(textBox2.Text);
                    numeroarticulos = double.Parse(textBox3.Text);
                    precioventa = precio* numeroarticulos;
                    iva = Math.Round(precioventa* 0.15, 2);
                    preciobruto = precioventa + iva;
            if (preciobruto >= 50)
                    {
                        descuento = Math.Round((preciobruto* 5) / 100, 2);
                    }
            else
            {
                descuento = 0;
            }
            totalpagar = preciobruto - descuento;
            
            
            
            label2.Text = (" Precio de venta : " + precioventa);
            label3.Text = (" Impuesto sobre el valor añadido (IVA) es:" + iva);
            label4.Text = (" Precio bruto es :" + preciobruto);
            label5.Text = (" Descuento es: " + descuento);
            label6.Text = (" Total a pagar: " + totalpagar);
         }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

