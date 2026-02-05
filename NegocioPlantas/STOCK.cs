using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Dominio;


    namespace NegocioPlantas
    {
        public class STOCK
        {
            public List<PlantasRuo> listar()

            {
                List<PlantasRuo> listado = new List<PlantasRuo>();
                SqlConnection conexion = new SqlConnection();
                SqlCommand comando = new SqlCommand();
                SqlDataReader lector;

                try
                {
                    conexion.ConnectionString = "server=.\\SQLEXPRESS; database= BaseRuoPlantas; integrated security=true;";

                    comando.CommandType = System.Data.CommandType.Text;
                    comando.CommandText = " SELECT    P.Nombre, P.Origen, P.Estacion, P.UrlImagen,  E.Descripcion,    P.Id_Elementos FROM Plantas P INNER JOIN Elementos E   ON P.Id_Elementos = E.ID;";
                    comando.Connection = conexion;

                    conexion.Open();
                    lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        PlantasRuo aux = new PlantasRuo();
                        aux.Nombre = (string)lector["Nombre"];
                        aux.Origen = (string)lector["Origen"];
                        aux.Estacion = (string)lector["Estacion"];
                        aux.UrlImagen = (string)lector["UrlImagen"];
                        aux.Tipo = new Elemento();
                        aux.Tipo.Descripcion = (string)lector["Descripcion"];

                        listado.Add(aux);

                    }
                    conexion.Close();
                    return listado;
                }
                catch (Exception exp)
                {
                    throw exp;

                }



            }


        }
    }


