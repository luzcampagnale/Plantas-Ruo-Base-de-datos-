using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DominioPlantas
{
    public  class Elemento
    {
        [DisplayName ("Descripción")]
        public string Descripcion { get; set; }
        public int  Id { get; set; }

        public override string ToString()
        {
            return Descripcion;
        }


    }
}
