using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio;

namespace Dominio
{
    public class PlantasRuo
    {
        public string Nombre { get; set; }
        public string Estacion { get; set; }
        public string Origen { get; set; }
        public string UrlImagen { get; set; }

        // composicion
        public Elemento Tipo { get; set; }
    }
}
