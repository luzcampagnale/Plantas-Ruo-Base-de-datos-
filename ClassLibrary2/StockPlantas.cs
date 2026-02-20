using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using DominioPlantas;

namespace NegocioPlantas
{
    public class StockPlantas
    {
      

        public List<EcoparquePlantasRuo> listar()

        {
            List<EcoparquePlantasRuo> listado = new List<EcoparquePlantasRuo>();
            SqlConnection conexion = new SqlConnection();
            SqlCommand comando = new SqlCommand();
            SqlDataReader Lector;

            try
            {
                conexion.ConnectionString = "server=.\\SQLEXPRESS; database= BaseRuoPlantas; integrated security=true;";

                comando.CommandType = System.Data.CommandType.Text;
                comando.CommandText = "SELECT P.Nombre, P.Origen, P.Estacion, P.UrlImagen, E.Descripcion, P.ID_Tipo,P.Cantidad FROM Plantas P  inner JOIN Elementos E ON P.ID_Tipo = E.ID;";
                comando.Connection = conexion;

                conexion.Open();
                Lector = comando.ExecuteReader();

                while (Lector.Read())
                {
                    EcoparquePlantasRuo aux = new EcoparquePlantasRuo();

                    // Nombre suele ser obligatorio, pero lo leemos con cuidado
                    aux.Nombre = (string)Lector["Nombre"];

                    // VALIDACIÓN PARA ORIGEN (Evita InvalidCast si está vacío en SQL)
                    if (!(Lector["Origen"] is DBNull))
                        aux.Origen = (string)Lector["Origen"];

                    // VALIDACIÓN PARA ESTACION
                    if (!(Lector["Estacion"] is DBNull))
                        aux.Estacion = (string)Lector["Estacion"];

                    // VALIDACIÓN PARA URLIMAGEN (Línea 63 corregida)
                    if (!(Lector["UrlImagen"] is DBNull))
                    {
                        aux.UrlImagen = (string)Lector["UrlImagen"];
                    }
                    else
                    {
                        // Opcional: puedes poner una imagen por defecto si es nulo
                        aux.UrlImagen = "https://via.placeholder.com/150";
                    }
                    // VALIDACIÓN PARA CANTIDAD
                   if (!(Lector["Cantidad"] is DBNull))
                       aux.Cantidad = (int)Lector["Cantidad"];

                  
                    ////////////////////////////////////////////////
                    aux.Tipo = new Elemento();
                    // Leemos la descripción del JOIN
                    aux.Tipo.Descripcion = (string)Lector["Descripcion"];
                    // Leemos el ID_Tipo para que el programa sepa qué categoría es
                    aux.Tipo.Id= (int)Lector["ID_Tipo"];
                    
                    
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

        public void Agregar(EcoparquePlantasRuo planta)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                
                datos.SetConsulta("INSERT INTO Plantas (Nombre, Origen,Estacion ,ID_Tipo,Cantidad) VALUES (@nombre, @origen, @estacion,@ID_Tipo,@Cantidad)");
                datos.setearParametro("@nombre", planta.Nombre);
                datos.setearParametro("@origen", planta.Origen);
                datos.setearParametro("@estacion", planta.Estacion);
                datos.setearParametro("@ID_Tipo", planta.Tipo.Id);
                datos.setearParametro("@Cantidad", planta.Cantidad);

                datos.ejecutarAccion();
            }
            catch (Exception exp)
            {
                throw exp;
            }

            finally
            {
                datos.CerrarConexion();
            }

        }
    }
}



