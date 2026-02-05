using Dominio;



namespace winforms

{
    public partial class Form1 : Form
    {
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
    }
}
