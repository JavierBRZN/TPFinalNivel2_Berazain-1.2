using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Dominio;
using AccionesBackend;

namespace Presentacion
{
    public partial class frmArticulos : Form // Declaración de la clase frmArticulos
    {



        private List<Articulo> listaArticulo; 
        // Lista que va a almacenar los artículos obtenidos desde la base de datos
        // Es un atributo del formulario, por lo que puede usarse en todos los métodos de esta clase
        public frmArticulos()
        {
            InitializeComponent();
        }


        // Constructor del formulario frmArticulos.
        // Se ejecuta automáticamente cuando se crea una instancia del formulario
        private void DgvArticulos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        
        {
            ConexionBaseDeDatos conexion = new ConexionBaseDeDatos();
            DgvArticulos.DataSource = conexion.Listar();
            // Inicializa todos los controles del formulario
            // (botones, grilla, picturebox, eventos, etc.)

        }

        // Evento Load del formulario.
        // Se ejecuta automáticamente cuando el formulario termina de cargarse en pantalla.
        private void frmArticulos_Load(object sender, EventArgs e)
        {
            ConexionBaseDeDatos conexion = new ConexionBaseDeDatos();
            // Se crea un objeto de la clase ConexionBaseDeDatos
            // para poder comunicarse con la base de datos.
            listaArticulo = conexion.Listar();
            // Se obtiene la lista de artículos desde la base de datos
            // y se guarda en el atributo listaArticulo.
            DgvArticulos.DataSource = listaArticulo;
            // Se asigna la lista de artículos como origen de datos del DataGridView.
            // Esto hace que la grilla muestre automáticamente los artículos.

            DgvArticulos.Columns["imagenUrl"].Visible = false; //esto es para que no se vea la url de la imagen (Oculta no borra)

            cargarImagen(listaArticulo[0].ImagenUrl);
            // Se carga en el PictureBox la imagen del primer artículo de la lista.
            // Esto permite que al iniciar el formulario ya se muestre una imagen.
        }



        // Evento SelectionChanged del DataGridView.
        // Se ejecuta cada vez que cambia la fila seleccionada (al hacer clic o moverse con el teclado)
        private void DgvArticulos_SelectionChanged(object sender, EventArgs e) //evento (rayito select change)
        {
            Articulo seleccionado = (Articulo)DgvArticulos.CurrentRow.DataBoundItem;
            // Se obtiene el objeto completo asociado a la fila actualmente seleccionada.
            // CurrentRow representa la fila activa en la grilla.
            // DataBoundItem contiene el objeto original (en este caso, un Articulo).
            cargarImagen(seleccionado.ImagenUrl);
            // Se carga la imagen correspondiente al artículo seleccionado,
            // usando la URL almacenada en la propiedad ImagenUrl.
        }


        // Método auxiliar que se encarga exclusivamente de cargar una imagen en el PictureBox.
        // Recibe como parámetro la URL de la imagen.
        private void cargarImagen(string imagen)
        {
            try
            {
                pbxArticulo.Load(imagen);
                // Intenta cargar la imagen desde la URL recibida.
                // Si la URL es válida y hay conexión, la imagen se muestra correctamente.
            }
            catch ( Exception ex)
            {
                pbxArticulo.Load("https://img.freepik.com/vector-gratis/pequenas-personas-que-examinan-advertencia-error-sistema-operativo-pagina-web-aislaron-ilustracion-plana_74855-11104.jpg");
                // Si ocurre un error (URL inválida, sin conexión, imagen inexistente, etc.),
                // se carga una imagen genérica de error para evitar que la aplicación se rompa.
            }

        }

        //Con este evento abro mi formulario desde el boton
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            frmAltaArticulo alta = new frmAltaArticulo();
            alta.ShowDialog(); //esto es para que no me permita abrir otra pestaña hasta terminar el formulario

            
        }
    }
}
