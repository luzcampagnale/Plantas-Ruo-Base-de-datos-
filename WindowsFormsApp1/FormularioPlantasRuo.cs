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
        public FormularioPlantasRuo()
        {
            InitializeComponent();
        }

        private void Aceptarboton_Click(object sender, EventArgs e)
        {
            EcoparquePlantasRuo plantas = new EcoparquePlantasRuo();
            StockPlantas negocio = new StockPlantas();
            try
            {
                plantas.Nombre = nombre1.Text;
                plantas.Estacion = estacion2.Text;
                plantas.Origen = origen3.Text;
                plantas.UrlImagen = UrlImagen.Text;
                plantas.Cantidad = (int)cantnum.Value;
                plantas.Tipo = (Elemento)combotipo.SelectedItem;


                negocio.Agregar(plantas);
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
            }
            catch (Exception exp)
            {

                MessageBox.Show(exp.ToString());
            }
        }
    }
}
