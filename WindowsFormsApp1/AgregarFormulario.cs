using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DominioPlantas;
using NegocioPlantas;


namespace WindowsFormsApp1
{
    public partial class Imagen : Form
    {
        private EcoparquePlantasRuo plantasRuo = null;
        public Imagen()
        {
            InitializeComponent();
        }
        public Imagen(EcoparquePlantasRuo nuevasplantas)
        {
            InitializeComponent();
            this.plantasRuo = nuevasplantas;
        }


        private void Cancelar2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Aceptar1_Click(object sender, EventArgs e)
        {
            // EcoparquePlantasRuo plantas = new EcoparquePlantasRuo(); 
            StockPlantas negocio = new StockPlantas();
            try
            {
                EcoparquePlantasRuo planta = new EcoparquePlantasRuo();
                planta.Nombre = cajaNombre1.Text;
                planta.Estacion = caja2.Text;
                planta.Origen = caaja3.Text;
                planta.UrlImagen = imagenUrl.Text;
                planta.Tipo = (Elemento)comboBoxPlanta.SelectedItem;
                planta.Cantidad = (int)numCantidad.Value;

                negocio.Agregar(planta);
                MessageBox.Show("Agregado Exitosamente");
                Close();
            }
            catch (Exception exp)
            {

                MessageBox.Show(exp.ToString());
            }
        }

     


        

    


        private void AgregarFormulario_Load(object sender, EventArgs e)
        {
            ElementoNegocio negocio = new ElementoNegocio();
            try
            {
                comboBoxPlanta .DataSource = negocio.listar(); 
                comboBoxPlanta .ValueMember = "Id";
                comboBoxPlanta .DisplayMember = "Descripcion";

                if (plantasRuo != null) { 
                plantasRuo.Nombre=Nombre1.Text;
                plantasRuo.Estacion=estacion2.Text;
                plantasRuo.Origen = caaja3.Text;
                plantasRuo.Cantidad= (int)numCantidad.Value;
                plantasRuo.UrlImagen= imagenUrl.Text;
                    CargarImagen(plantasRuo.UrlImagen);
                }
            }
            catch (Exception exp)
            {

                MessageBox.Show (exp.ToString ());
            }
        }

       private void Urlimagen_Leave(object sender, EventArgs e)
        {
            CargarImagen(imagenUrl.Text);
        }
        private void CargarImagen(string imagen)
        {
            try
            {
                   pictureBox1.Load(imagen);
                
            }
            catch (Exception exp)
            {
                pictureBox1.Load("https://via.placeholder.com/150");
                return;
            }


        }
      

        private void cantidad6_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

      
    }
}
