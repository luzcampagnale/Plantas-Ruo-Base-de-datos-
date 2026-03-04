using DominioPlantas;
using NegocioPlantas;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class AppPlantasRuo : Form
    {
        private List<EcoparquePlantasRuo> listaPlantas;
    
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
            listaPlantas = negocio.listar();
           
            datos.DataSource = listaPlantas;
            OcultarColumnas();

            datos.AllowUserToAddRows = false;
            if (listaPlantas != null && listaPlantas.Count > 0)
            {
                CargarImagen(listaPlantas[0].UrlImagen);
            }


        }
        private void OcultarColumnas()
        {

            datos.Columns["UrlImagen"].Visible = false;
            datos.Columns["ID_Tipo"].Visible = false;
            datos.Columns["idPlanta"].Visible = false;
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {

            if (datos.CurrentRow != null)
            {
               EcoparquePlantasRuo  seleccionado = (EcoparquePlantasRuo)datos.CurrentRow.DataBoundItem;
                CargarImagen(seleccionado.UrlImagen);
            }

        }

        private void CargarImagen(string imagen)
        {
            try
            {
                PictureboxPlantas.Load(imagen);
            }
            catch (Exception exp)
            {

                PictureboxPlantas.Load("https://developers.elementor.com/docs/assets/img/elementor-placeholder-image.png");

            }


        }




        private void Eliminartxt_Click(object sender, EventArgs e)
        {
            Eliminacion();
        }






        private void Eliminacion(bool logico = false)
        {
            StockPlantas negocio = new StockPlantas();
            EcoparquePlantasRuo seleccionado;
            try
            {
                DialogResult respuesta = MessageBox.Show("¿Queres eliminar ?", "Elimanado", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (respuesta == DialogResult.Yes)
                {
                    seleccionado = (EcoparquePlantasRuo)datos.CurrentRow.DataBoundItem;
                    if (logico)
                    {
                        negocio.EliminacionLogica(seleccionado.idPlanta);
                    }
                    else
                    {
                        negocio.eliminar(seleccionado.idPlanta);
                    }
                    ImagenCargada();
                }
            }
            catch (Exception exp)
            {

                MessageBox.Show(exp.ToString());
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            List<EcoparquePlantasRuo> listaFiltrada;
            string filtro = textBox1.Text;
            if (filtro.Length>=2)
            {
                listaFiltrada = listaPlantas.FindAll(x => x.Nombre.ToUpper().Contains(filtro.ToUpper()));
            }
            else
            {
                listaFiltrada = listaPlantas;
            }
            datos.DataSource = null;
            datos.DataSource = listaFiltrada;
            OcultarColumnas();
        }

        private void Aceptartxt_Click(object sender, EventArgs e)
        {
            FormularioPlantasRuo agregar= new FormularioPlantasRuo();
            agregar.ShowDialog();
            ImagenCargada();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            EcoparquePlantasRuo seleccionado;
            seleccionado = (EcoparquePlantasRuo)datos.CurrentRow.DataBoundItem;

            FormularioPlantasRuo modificar = new FormularioPlantasRuo(seleccionado);

            modificar.ShowDialog();
            ImagenCargada();
        }

        
    }

    }

    

