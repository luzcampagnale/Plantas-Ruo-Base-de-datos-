using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using DominioPlantas;
using System.Security.Cryptography.X509Certificates;

namespace NegocioPlantas
{
    public class AccesoDatos
    {
        public SqlDataReader Lector { get; set; }
        private SqlConnection conexion;
        private SqlCommand comando;
       

        // hago un constructor, paso la cadena de conexion
        public AccesoDatos()
        {
            conexion = new SqlConnection("server=.\\SQLEXPRESS; database= BaseRuoPlantas; integrated security=true;");

        }
        public void setearParametro(string nombre, object valor)
        {
            comando.Parameters.AddWithValue(nombre, valor);
        }

        public void SetConsulta(string consulta)
        {
            if (comando == null)
            {
                comando = new System.Data.SqlClient.SqlCommand();
            }
            comando.CommandType = System.Data.CommandType.Text;
            comando.CommandText = consulta;

        }

       

        public void EjecutarLectura()
        {
            
            comando.Connection = conexion;
            try
            {
                conexion.Open();
                Lector = comando.ExecuteReader();
            }
            catch (Exception exp)
            {

                throw exp;
            }
        }

        public void ejecutarAccion()
        {
            comando.Connection = conexion;
            try
            {
                conexion.Open();
                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void CerrarConexion()
        {
            if (Lector != null)
            {
                Lector.Close();
                conexion.Close();
            }
        }
    }
}

