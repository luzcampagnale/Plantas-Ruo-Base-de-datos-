using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dominio;
using NegocioPlantas; 


namespace basededatosRUO
{
    public partial class Form1 : Form
    {
        private List<PlantasRuo> listaPlanta;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            STOCK stockplantas = new STOCK();
            dataGridView1.DataSource = stockplantas.listar();
            dataGridView1.DataSource = stockplantas.listar();
            dataGridView1.Columns["UrlImagen"].Visible = false;
            listaPlanta = stockplantas.listar();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            PlantasRuo seleccionado = (PlantasRuo)dataGridView1.CurrentRow.DataBoundItem;
            pictureBox1.Load(seleccionado.UrlImagen);
        }



    }
}
