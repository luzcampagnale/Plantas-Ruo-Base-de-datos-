using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DominioPlantas
{

    public class EcoparquePlantasRuo
    {
        public string Nombre { get; set; }
        [DisplayName("Estación")]
        public string Estacion { get; set; }
        public string Origen { get; set; }
        public string UrlImagen { get; set; }
        public int Cantidad { get; set; }
        public  int ID_Tipo { get; set; }
        public int idPlanta { get; set; }

        // composicion
        public Elemento Tipo { get; set; }
        
       

        public EcoparquePlantasRuo()
        {
            Tipo = new Elemento();
        }
    }
}

