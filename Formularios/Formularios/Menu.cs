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
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        public  void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
        public void horasExtrasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormHorasExtras frm = new FormHorasExtras();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Horas Extras");
        }
        private void descuentoDeSueldoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDescuentoSueldo frm = new FormDescuentoSueldo();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Descuento de Sueldo");
        }

        private void descuentoBasicoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDescuentoBasico frm = new FormDescuentoBasico();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Descuento Basico");
        }
        private void segundosAMinutosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SegundosA_Minutos frm = new SegundosA_Minutos();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Segundos a Minutos");  
        }

        private void minutosADiasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MinutosDias frm = new MinutosDias();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Minutos a Dias");  
        }

        private void sumaDeLosNNaturalesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SumaNumNaturales frm = new SumaNumNaturales();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Suma de los N Naturales");
        }

        private void sumaDeSalariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SumaSalarios frm = new SumaSalarios();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Suma de Salarios");
        }

        private void pagoDeHorasTrabajadasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PagoHorasTrabajadas frm = new PagoHorasTrabajadas();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Pago de Horas Trabajadas");
        }

        private void promedioYAprobacionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PromedioAprobaciones frm = new PromedioAprobaciones();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Promedio y Aprobaciones");
        }

        private void sumaDeDigitosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SumaDigitos frm = new SumaDigitos();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Suma de Digitos");
        }
        private void impuestoBrutoSobreCompraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ImpuestoBruto frm = new ImpuestoBruto();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Impuesto Bruto sobre Compra");
        }

        private void num50ParesPositivosYNegativosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Num50ParesPositivosN frm = new Num50ParesPositivosN();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Números Pares Positivos y Negativos");
        }

        private void factorialDeUnNumeroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FactorialNum frm = new FactorialNum();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Factorial de un Número");
        }

        private void calcularMedia100NumToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Media100Num frm = new Media100Num();    
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Media de 100 Números");
        }

        private void calcularLaSumaDe20A400ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Suma20_400 frm = new Suma20_400();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Suma de 20 a 400");
        }

        private void escribirVocalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EscribirVocal frm = new EscribirVocal();    
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Escribir Vocal");
        }

        private void tieneFraccionariaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BuscarFraccionaria frm = new BuscarFraccionaria();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Buscar Fraccionaria"); 
        }

        private void ecuacionesCuadraticasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EcuacionesCuadraticas frm = new EcuacionesCuadraticas();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Ecuaciones Cuadraticas");
        }

        private void clasificacionSegunDeporteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClasificaciónDeporte frm = new ClasificaciónDeporte();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Clasificación según Deporte");
        }

        private void controladorDeIngresosConClavesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ControladorIngresos frm = new ControladorIngresos();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Controlador de Ingresos con Claves");
        }

        private void calculadoraBasicaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CalculadoraBasica frm = new CalculadoraBasica();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Calculadora Basica");
        }

        private void cuboYRaizCuadradaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CuboRaizCuadrada frm = new CuboRaizCuadrada();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Cubo y Raiz Cuadrada");
        }

        private void calculadora2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Calculadora2 frm = new Calculadora2();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Calculadora 2");
        }

        private void calcularAreaTrianguloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CalcularAreaTriangulo frm = new CalcularAreaTriangulo();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Calcular Area de un Triángulo");
        }

        private void hipotenusaTrianguloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CalcularHipotenusa frm = new CalcularHipotenusa();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Hipotenusa de un Triángulo");
        }

        private void longitudDeCircunferenciaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Circuferencia frm = new Circuferencia();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Longitud de Circunferencia");
        }

        private void consumosEnRestauranteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ConsumosRestaurante frm = new ConsumosRestaurante();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Consumos en Restaurante");
        }

        private void calcularNumeroEnterosDesdeEl8ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CalcularNumDes8 frm = new CalcularNumDes8();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Calcular Números Enteros desde el 8");
        }

        private void formularioDeNotasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormularioNotas frm = new FormularioNotas();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Notas");
        }

        private void categoria3ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void compañiaDeCajasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            compañiacajas frm = new compañiacajas();
            frm.Show();
            MessageBox.Show("Bienvenido al formulario de Notas");
        }
    }
}
