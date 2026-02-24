using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Elemento
    //Propiedad pública que almacena el identificador del elemento
    

    {
        public int Id { get; set; }
        //Propiedad pública que almacena la descripción del elemento (lo visible para el usuario)


        public string Descripcion { get; set; }
        // Sobrescribe el método ToString() heredado de Object

        public override string ToString()
        {
            // Devuelve la descripción cuando el objeto se convierte a texto
            // (por ejemplo, al mostrarse en un ComboBox o ListBox)
            return Descripcion;
        }
    }
}
