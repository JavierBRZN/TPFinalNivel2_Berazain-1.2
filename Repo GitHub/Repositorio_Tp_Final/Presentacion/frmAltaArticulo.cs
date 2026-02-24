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
    public partial class frmAltaArticulo : Form
    {
        public frmAltaArticulo()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close(); //CONFIGURADO EL BOTON CANCELAR
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {



            Articulo art = new Articulo();
            ConexionBaseDeDatos conect = new ConexionBaseDeDatos();


            try
            {
                art.Codigo = (txtCodigo.Text);
                art.Nombre = txtNombre.Text;
                art.Descripcion = txtDescripcion.Text;
                art.Precio = int.Parse(txtPrecio.Text); //ya cargue mi nuevo articulo

                art.Categoria = (Elemento)cboCategoria.SelectedItem;
                art.Marca = (Elemento)cboMarca.SelectedItem;

                conect.agregar(art);
                MessageBox.Show("Agregado exitosamente!!");
                Close();


            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }




        }

        private void frmAltaArticulo_Load(object sender, EventArgs e)
        {
            ElementoArticulos elementoArticulos = new ElementoArticulos();
            try
            {
                cboCategoria.DataSource = elementoArticulos.listar(); //este va a ser para la categoria
                cboMarca.DataSource = elementoArticulos.listar();     //este va a ser para las marcas

                

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }


           





        }
    }
}
