using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using NegocioPlantas;
using DominioPlantas;

namespace WindowsFormsApp1
{
    public partial class AppPlantasRuo : Form
        {
        
        private List<EcoparquePlantasRuo> listados;
        public AppPlantasRuo()
        {
            InitializeComponent();
        }
   



        private void Form1_Load(object sender, EventArgs e)
        {
         ImagenCargada();

        }

        private void ImagenCargada()
        {
              StockPlantas negocio = new StockPlantas();
            listados = negocio.listar();
            datos.DataSource = listados;
            datos.Columns["UrlImagen"].Visible = false;
           
            datos.AllowUserToAddRows = false;

            CargarImagen(listados[0].UrlImagen);
          
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            EcoparquePlantasRuo seleccionado = (EcoparquePlantasRuo)datos.CurrentRow.DataBoundItem;
            

            CargarImagen(seleccionado.UrlImagen);
        }

           private void CargarImagen (string imagen) {
            try
            {
                PictureboxPlantas.Load(imagen);
            }
            catch (Exception exp)
            {

                PictureboxPlantas.Load("https://developers.elementor.com/docs/assets/img/elementor-placeholder-image.png");
                PictureboxPlantas.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        
        
        }
        
        

        private void agregarApp_Click(object sender, EventArgs e)
        {
           FormularioPlantasRuo agregar = new FormularioPlantasRuo();
            agregar.ShowDialog();
            ImagenCargada();
        }

        public void Modificar2_Click(object sender, EventArgs e)
        {
            EcoparquePlantasRuo seleccionado;
            seleccionado = (EcoparquePlantasRuo)datos.CurrentRow.DataBoundItem;

            FormularioPlantasRuo modificar = new FormularioPlantasRuo(seleccionado);
                        
            modificar.ShowDialog();
            ImagenCargada();
           






        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
