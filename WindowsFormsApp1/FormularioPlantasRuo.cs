using DominioPlantas;
using NegocioPlantas;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1


{
    public partial class FormularioPlantasRuo : Form
    {

        private EcoparquePlantasRuo plantasRuo = null;
        public FormularioPlantasRuo()
        {
            InitializeComponent();
        }

        public FormularioPlantasRuo(EcoparquePlantasRuo plantasRuo)
        {
            InitializeComponent();
            this.plantasRuo = plantasRuo;   
            Text = "Modificar Planta";
        }

        private void Aceptarboton_Click(object sender, EventArgs e)
        {
           // EcoparquePlantasRuo plantas = new EcoparquePlantasRuo();
            StockPlantas negocio = new StockPlantas();
           
            try
            {
                if (plantasRuo == null)
                    plantasRuo = new EcoparquePlantasRuo();

                plantasRuo.Nombre = cajanombre1.Text;
                plantasRuo.Estacion = cajaestacion2.Text;
                plantasRuo.Origen = cajaorigen3.Text;
                plantasRuo.UrlImagen = imagenurl.Text;
                plantasRuo.Cantidad = (int)cantnum.Value;
                plantasRuo.Tipo = (Elemento)combotipo.SelectedItem;
                


                negocio.Agregar(plantasRuo);
                
             
                MessageBox.Show("Plantas agregadas con exito");
                Close();



            }
            catch (Exception exp)
            {

                  MessageBox.Show(exp.ToString());
            }
        }

        private void cancelarboton_Click(object sender, EventArgs e)
        {
            Close();
        }

        

        private void Descripcion2_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxplantas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FormularioPlantasRuo_Load(object sender, EventArgs e)
        {
            ElementoNegocio negocio = new ElementoNegocio();
            
            try
            {
                combotipo.DataSource = negocio.listarelementos();
                combotipo.DisplayMember="Descripcion";
                combotipo.ValueMember = "Id";

                if (plantasRuo != null)
                {
                    cajanombre1.Text = plantasRuo.Nombre;
                    cajaestacion2.Text = plantasRuo.Estacion;
                    cajaorigen3.Text = plantasRuo.Origen;
                    imagenurl.Text = plantasRuo.UrlImagen;
                    cantnum.Value = plantasRuo.Cantidad;
                    CargarImagen(plantasRuo.UrlImagen);
                    combotipo.SelectedValue = plantasRuo.Tipo.Id;
                }
            }
            catch (Exception exp)
            {

                MessageBox.Show(exp.ToString());
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void imagenurl_Leave(object sender, EventArgs e)
        {
            CargarImagen(imagenurl.Text);
        }
        private void CargarImagen(string imagen)
        {
            try
            {
                picturePlanta.Load(imagen);
            }
            catch (Exception exp)
            {

                picturePlanta.Load("https://developers.elementor.com/docs/assets/img/elementor-placeholder-image.png");
                picturePlanta.SizeMode = PictureBoxSizeMode.StretchImage;
            }


        }
        private void picturePlanta_Click(object sender, EventArgs e)
        {

        }
    }
}
