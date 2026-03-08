using DominioPlantas;
using NegocioPlantas;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.Odbc;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace WindowsFormsApp1


{
    public partial class FormularioPlantasRuo : Form
    {

        private EcoparquePlantasRuo plantasRuo = null;
        private OpenFileDialog archivo = null;
        public FormularioPlantasRuo()
        {
            InitializeComponent();
            nombre1.KeyPress += ValidacionAgregarsoloLetras;
            estacion2.KeyPress += ValidacionAgregarsoloLetras;
            origen3.KeyPress += ValidacionAgregarsoloLetras;
        }

        public FormularioPlantasRuo(EcoparquePlantasRuo plantasRuo)
        {
            InitializeComponent();
            this.plantasRuo = plantasRuo;   
            Text = "Modificar Planta";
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
        private void Aceptarb1_Click(object sender, EventArgs e)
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


                if (plantasRuo.idPlanta != 0)
                {
                    negocio.modificar(plantasRuo);
                    MessageBox.Show("Plantas modificadas con exito");
                }
                else
                {
                    negocio.Agregar(plantasRuo);
                    MessageBox.Show("Plantas agregadas con exito");
                }
                //Guarda imagen de manera local
                if (archivo != null & !(imagenurl.Text.ToUpper().Contains("HTPP")))
                {
                    File.Copy(archivo.FileName, ConfigurationManager.AppSettings["imagenesRuo"] + archivo.SafeFileName);
                }




                Close();



            }
            catch (Exception exp)
            {

                MessageBox.Show(exp.ToString());
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Close();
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
        

        private void imagen_Click(object sender, EventArgs e)
        {
            OpenFileDialog archivo= new OpenFileDialog();
            archivo.Filter = "jpg|*.jpg;|png|*.png";    
            if (archivo.ShowDialog() == DialogResult.OK)
            {
                imagenurl.Text = archivo.FileName;
                CargarImagen(archivo.FileName);
            }
          //  File.Copy(archivo.FileName,ConfigurationManager.AppSettings["imagenesRuo"]+ archivo.SafeFileName);
        }


        //Validacion para agregar
        private void ValidacionAgregarsoloLetras(object sender, KeyPressEventArgs e)
        {
            if (!char .IsLetter(e.KeyChar)&& !char.IsControl(e.KeyChar) && !char.IsSeparator( e.KeyChar))
                {
                e.Handled = true;
                Control ctrl = (Control)sender;
                toolTip1.Show("Solo se permiten letras en este campo", ctrl, 0, -20, 2000);
            }
        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }

        private void combotipo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
    }

