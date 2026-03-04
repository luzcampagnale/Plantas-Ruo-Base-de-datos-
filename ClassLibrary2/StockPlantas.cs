using System;
using System.Collections.Generic;
using System.Data.Common;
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
               comando.CommandText = "SELECT P.Nombre,P.idPlanta ,P.Origen, P.Estacion, P.UrlImagen, E.Descripcion, P.ID_Tipo,P.Cantidad FROM Plantas P  inner JOIN Elementos E ON P.ID_Tipo = E.ID AND P.Activo=1";
                comando.Connection = conexion;

                conexion.Open();
                Lector = comando.ExecuteReader();

                while (Lector.Read())
                {
                    EcoparquePlantasRuo aux = new EcoparquePlantasRuo();

                   aux.idPlanta = (int)Lector["IdPlanta"];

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
                    aux.Tipo.Id = (int)Lector["ID_Tipo"];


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
                datos.SetConsulta("INSERT INTO Plantas (Nombre, Origen, Estacion, ID_Tipo, Cantidad, UrlImagen) VALUES (@nombre, @origen, @estacion, @ID_Tipo, @Cantidad, @urlImagen)");
                datos.setearParametro("@nombre", planta.Nombre);
                datos.setearParametro("@origen", planta.Origen);
                datos.setearParametro("@estacion", planta.Estacion);
                datos.setearParametro("@ID_Tipo", planta.Tipo.Id);
                datos.setearParametro("@Cantidad", planta.Cantidad);
                datos.setearParametro("@urlImagen", planta.UrlImagen);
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
        public void modificar(EcoparquePlantasRuo planta)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.SetConsulta("UPDATE Plantas SET Nombre = @nombre,Origen = @origen,Estacion = @estacion,UrlImagen = @urlimagen, ID_Tipo = @ID_Tipo, Cantidad = @cantidad WHERE IdPlanta = @idPlanta;");
                datos.setearParametro("@nombre", planta.Nombre);
                datos.setearParametro("@origen", planta.Origen);
                datos.setearParametro("@estacion", planta.Estacion);
                datos.setearParametro("@urlImagen", planta.UrlImagen);
                datos.setearParametro("@ID_Tipo", planta.Tipo.Id);
                datos.setearParametro("@cantidad", planta.Cantidad);
                datos.setearParametro("idPlanta", planta.idPlanta);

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

        public void eliminar(int idPlanta) {
            try
            {
                AccesoDatos datos = new AccesoDatos();
                datos.SetConsulta("DELETE FROM Plantas WHERE IdPlanta = @idPlanta");
                datos.setearParametro("@idPlanta", idPlanta);
                datos.ejecutarAccion();
                
            }
            catch (Exception exp)
            {

                throw exp;
            }
        
        
        
        }

        public void EliminacionLogica(int idPlanta)

        {
            try
            {
                AccesoDatos datos = new AccesoDatos();
                datos.SetConsulta("update Plantas set Activo =0 where idPlanta=@idPlanta");
                datos.setearParametro("@idPlanta",idPlanta);
                datos.ejecutarAccion();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}




