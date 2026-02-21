using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using AppPlantasRuo.AppPlantasRuo;

namespace AppPlantasRuo
{
    class NegocioPlantas
    {

        public List<PlantasRuo> listaPlantas()
        {
            List<PlantasRuo> plantasListas = new List<PlantasRuo>();
            SqlConnection conexion = new SqlConnection();
        SqlCommand comando = new SqlCommand();
        SqlDataReader lector;
            try
            {
                
                conexion.ConnectionString  ="Server=LULA\\SQLEXPRESS;Database=BaseRuoPlantas;Trusted_Connection=True;";
                
                comando.CommandType = System.Data.CommandType.Text;
                comando.CommandText = "SELECT    P.Nombre, P.Origen, P.Estacion, P.UrlImagen,  E.Descripcion,    P.Id_Elementos FROM Plantas P INNER JOIN Elementos E   ON P.Id_Elementos = E.ID;;";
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
                    aux.
                    aux.Tipo.Descripcion = (string)lector["Tipo"];
              
                    plantasListas.Add(aux);    


                }
                conexion.Close();
                return plantasListas;

            }
            catch (Exception exp)
            {

                throw exp;
            }

	}

}
    }


    
     

