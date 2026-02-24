using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Security.Cryptography.X509Certificates;
using System.Runtime.InteropServices.ComTypes;

namespace AccionesBackend
{
    public class AccesoDatos
    {
        //atributos para establecer una conexion 
        private SqlConnection conexion; 
        private SqlCommand comando;
        private SqlDataReader lector; //el lector es privado

        //entonces creo una propiedad publica para leerlo desde el exterior
        public SqlDataReader Lector
        {
            get { return lector; }
        }


        //creo un constructor para pasarle la cadena de conexion a la base de datos
        public AccesoDatos()
        {
            //y la paso por parametros, centralizada
            conexion = new SqlConnection("server=DESKTOP-7QOFH5V\\SQLEXPRESS; database=CATALOGO_DB; integrated security=true");
            comando = new SqlCommand();
        }

        //creo una funcion para darle un tipo(type) y darle la consulta (text)
        public void setearConsulta(string consulta)
        {
            comando.CommandType = System.Data.CommandType.Text;
            comando.CommandText = consulta; 

        }

        //creo otra funcion para realizar la lectura y guardarlo en el lector
        public void ejecutarLectura()
        {
            comando.Connection = conexion;

            try
            {
                conexion.Open();
                lector = comando.ExecuteReader();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        //agregar una funcion para ejecutar la accion (Agregar Articulo)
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



        public void setearParametro(string nombre, object valor)
        {
            comando.Parameters.AddWithValue(nombre, valor); 
        }









        //agrego una funcion para cerrar la conexion

        public void cerrarConexion()
        {
            if (lector != null)
                lector.Close();
            conexion.Close();
        }










    }
}
