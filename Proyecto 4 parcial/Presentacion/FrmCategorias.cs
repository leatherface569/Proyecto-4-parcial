using Proyecto_4_parcial.Modelos;
using Proyecto_4_parcial.Negocio;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class FrmCategorias : Form
    {
        private TallerServicio negocio = new TallerServicio();
        //Constructor del formulario que inicializa los controles.
        public FrmCategorias()
        {
            InitializeComponent();
            txtNombre.MaxLength = 60;
            txtDescripcion.MaxLength = 200;
            dgvDatos.Columns.Add("Id", "ID");
            dgvDatos.Columns.Add("Nombre", "Nombre");
            dgvDatos.Columns.Add("Descripcion", "Descripción");
            dgvDatos.CellClick += dgvDatos_CellClick;
        }

        private int idSeleccionado;
        //Constructor del formulario que recibe el servicio de negocio.
        public FrmCategorias(TallerServicio servicio) : this()
        {
            negocio = servicio;
        }

        //Boton para validar y guardar los datos capturados.
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
                errorProvider1.SetError(txtNombre, "Escribe el nombre.");
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
                errorProvider1.SetError(txtDescripcion, "Escribe la descripción.");
            if (errorProvider1.HasErrors)
                return;
            try
            {
                CategoriaRefaccion categoria = new CategoriaRefaccion();
                categoria.Id = idSeleccionado;
                categoria.Nombre = txtNombre.Text.Trim();
                categoria.Descripcion = txtDescripcion.Text.Trim();
                negocio.GuardarCategoria(categoria);
                MessageBox.Show("Categoría guardada.");
                btnBorrar_Click(sender, e);
                btnMostrar_Click(sender, e);
            }
            catch (FormatException)
            {
                MessageBox.Show("Revisa los campos numéricos. Escribe un número válido y no dejes el campo vacío.");
            }
            catch (OverflowException)
            {
                MessageBox.Show("El número es demasiado grande. Escribe uno dentro del rango permitido.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        //Boton para consultar los registros y mostrarlos en la tabla.
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            try
            {
                dgvDatos.Rows.Clear();
                foreach (CategoriaRefaccion categoria in negocio.ObtenerCategorias())
                    dgvDatos.Rows.Add(categoria.Id, categoria.Nombre, categoria.Descripcion);
            }
            catch (FormatException)
            {
                MessageBox.Show("Revisa los campos numéricos. Escribe un número válido y no dejes el campo vacío.");
            }
            catch (OverflowException)
            {
                MessageBox.Show("El número es demasiado grande. Escribe uno dentro del rango permitido.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        //Evento para cargar los datos del registro seleccionado en la tabla.
        private void dgvDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            idSeleccionado = Convert.ToInt32(dgvDatos.Rows[e.RowIndex].Cells[0].Value);
            txtNombre.Text = Convert.ToString(dgvDatos.Rows[e.RowIndex].Cells[1].Value);
            txtDescripcion.Text = Convert.ToString(dgvDatos.Rows[e.RowIndex].Cells[2].Value);
        }

        //Boton para limpiar la captura y quitar la selección actual.
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            idSeleccionado = 0;
            txtNombre.Clear();
            txtDescripcion.Clear();
        }

        //Boton para cerrar el formulario.
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
