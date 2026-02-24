using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Dominio;

namespace AccionesBackend
{
    public class ElementoArticulos //Define una clase pública llamada ElementoArticulos. Esta clase se encarga de traer datos desde la base de datos.
    {
        public List<Elemento> listar() //METODO (Devuelve una lista de objetos Elemento)
            
        {
            List<Elemento> lista = new List<Elemento>(); //Se crea una lista vacía donde se van a guardar los resultados
            AccesoDatos datos = new AccesoDatos();       //Se crea un objeto que maneja la conexión a la base de datos

            try
            {
                datos.setearConsulta("SELECT ID, DESCRIPCION FROM CATEGORIAS");//Traeme las columnas ID y DESCRIPCION de la tabla CATEGORIAS
                                                                                                                  
                datos.ejecutarLectura(); //abre la conexion/ ejecuta el SELECT/ se cargan los resultados en un lector

                

                while (datos.Lector.Read()) //mientras hayan filas en el resultado (READ() avanza a la siguiente fila) // (devuelve true si existe una fila)
                {
                    Elemento aux = new Elemento(); //Crear objeto por cada fila

                    aux.Id = (int)datos.Lector["id"]; //Toma el valor de la columna "id" y lo convierte a entero

                    aux.Descripcion = (string)datos.Lector["Descripcion"]; //Toma el valor de la columna "Descripcion" y lo convierte a string

                    lista.Add(aux); //Agrega el objeto creado a la lista, esto se repite por cada fila de la base
                }

                return lista; //Cuando termina de leer todo, devuelve la lista completa.
            }
            catch (Exception ex) //si ocurre un error lo captura
            {
                throw ex; // lo vuelve a lanzar
            }
            finally
            {
                datos.cerrarConexion(); //Cierra la conexión a la base de datos, haya error o no
            }







        }
    }
}
