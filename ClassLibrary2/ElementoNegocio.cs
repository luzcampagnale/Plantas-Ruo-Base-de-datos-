

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NegocioPlantas;
using DominioPlantas;


namespace  NegocioPlantas
{
    public class ElementoNegocio
    {
        public List<Elemento> listarelementos()
        {
          
        List<Elemento> lista= new List<Elemento>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.SetConsulta("Select ID, Descripcion  FROM Elementos");
                datos.EjecutarLectura();

                while (datos.Lector.Read())
                {
                    Elemento aux = new Elemento();
                    aux.Id = (int)datos.Lector["ID"];
                    aux.Descripcion = (string)datos.Lector["Descripcion"];
                    lista.Add(aux);
                }
                return lista;
            }
            catch (Exception exp)
            {

                throw exp;
            }
            finally {
                datos.CerrarConexion();
            }
        }





    }
    
    
    }
