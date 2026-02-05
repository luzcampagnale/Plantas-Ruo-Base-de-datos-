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
            dataGridView1.DataSource = listados;
            dataGridView1.Columns["UrlImagen"].Visible = false;
   
            CargarImagen(listados[0].UrlImagen);
          
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            EcoparquePlantasRuo seleccionado = (EcoparquePlantasRuo)dataGridView1.CurrentRow.DataBoundItem;
            

            CargarImagen(seleccionado.UrlImagen);
        }

           private void CargarImagen (string imagen) {
            try
            {
                PictureboxPlantas.Load(imagen);
            }
            catch (Exception exp)
            {

                PictureboxPlantas.Load("https://img.freepik.com/vector-premium/icono-imagen-aislado-sobre-fondo-blanco-ilustracion-vectorial_736051-240.jpg?semt=ais_hybrid&w=740&q=80");
            }
        
        
        }
        
        

        private void agregarApp_Click(object sender, EventArgs e)
        {
            Imagen agregar = new Imagen();
            agregar.ShowDialog(); 
            ImagenCargada();
        }

        private void Modificar2_Click(object sender, EventArgs e)
        {
            EcoparquePlantasRuo seleccionado;
                seleccionado = (EcoparquePlantasRuo)dataGridView1.CurrentRow.DataBoundItem;
           
            Imagen modificar = new Imagen(seleccionado);
            modificar.ShowDialog();
            ImagenCargada();
            
        
             

        }
    }
}
