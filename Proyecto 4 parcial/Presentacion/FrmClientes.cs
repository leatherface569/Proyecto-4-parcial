using System;
using System.Windows.Forms;
using Proyecto_4_parcial.Modelos;
using Proyecto_4_parcial.Negocio;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class FrmClientes : Form
    {
        private TallerServicio negocio = new TallerServicio();
        private int idSeleccionado = 0;
        private bool datosCargados = false;
        //Constructor del formulario que inicializa los controles.
        //InitializeComponent crea los controles; aquí se completan las propiedades necesarias para utilizar
        //la ventana.
        public FrmClientes()
        {
            InitializeComponent();
            new LimiteTexto(txtDireccion);
            new LimiteTexto(txtApellidos);
            new LimiteTexto(txtCorreo);
            new LimiteTexto(txtNombre);
            new LimiteTexto(txtBuscar);

            new LimiteTexto(txtTelefono, 9999999999m, 0);

            Shown += MostrarAlAbrir;
            dgvDatos.Columns.Add("Id", "Id");
            dgvDatos.Columns.Add("Nombre", "Nombre");
            dgvDatos.Columns.Add("Telefono", "Teléfono");
            dgvDatos.Columns.Add("Correo", "Correo");
            dgvDatos.Columns.Add("Apellidos", "Apellidos");
            dgvDatos.Columns.Add("Direccion", "Dirección");
            dgvDatos.Columns["Id"].FillWeight = 45;
            dgvDatos.Columns["Nombre"].FillWeight = 140;
            dgvDatos.Columns["Apellidos"].FillWeight = 170;
            dgvDatos.Columns["Telefono"].FillWeight = 130;
            dgvDatos.Columns["Correo"].FillWeight = 230;
            dgvDatos.Columns["Direccion"].FillWeight = 240;
            dgvDatos.Columns["Apellidos"].DisplayIndex = 2;
        }

        //Constructor del formulario que recibe el servicio de negocio.
        //Recibe la misma instancia de negocio para conservar el usuario y sus permisos al trabajar en este
        //formulario.
        public FrmClientes(TallerServicio servicio) : this()
        {
            negocio = servicio;
        }

        //Boton para validar y guardar los datos capturados.
        //Obtiene los valores capturados y llama a la capa de negocio; los catch muestran el problema si no
        //se completa la operación.
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos() == false)
                return;
            try
            {
                Cliente cliente = new Cliente(idSeleccionado, Nombre.Trim(), Telefono.Trim(), Correo.Trim());
                cliente.Apellidos = Apellidos.Trim();
                cliente.Direccion = Direccion.Trim();
                negocio.GuardarCliente(cliente);
                MessageBox.Show("Cliente guardado correctamente.");
                idSeleccionado = 0;
                LimpiarCampos();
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
                MessageBox.Show(ex.Message);
            }
        }

        //Boton para consultar los registros y mostrarlos en la tabla.
        //Limpia los resultados anteriores y agrega a la tabla los registros que devuelve la capa de
        //negocio.
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            if (sender == btnMostrar)
                txtBuscar.Clear();

            try
            {
                dgvDatos.Rows.Clear();
                foreach (Cliente cliente in negocio.ObtenerClientes())
                {
                    dgvDatos.Rows.Add(cliente.Id, cliente.Nombre, cliente.Telefono, cliente.Correo, cliente.Apellidos, cliente.Direccion);
                }
                datosCargados = true;
                FiltrarDatos();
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
                MessageBox.Show(ex.Message);
            }
        }

        //Boton para aplicar el texto de búsqueda a todas las columnas de la tabla.
        //El mismo filtro se ejecuta al escribir y no necesita convertir el texto en un Id.
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            txtBuscar_TextChanged(sender, e);
        }

        //Evento para cargar los datos del registro seleccionado en la tabla.
        //Lee el Id de la fila seleccionada y carga sus datos para consultarlos o modificarlos sin crear
        //otro registro.
        private void dgvDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            try
            {
                idSeleccionado = Convert.ToInt32(dgvDatos.Rows[e.RowIndex].Cells[0].Value);
                Cliente cliente = negocio.ObtenerCliente(idSeleccionado);
                Nombre = cliente.Nombre;
                Telefono = cliente.Telefono;
                Correo = cliente.Correo;
                Apellidos = cliente.Apellidos;
                Direccion = cliente.Direccion;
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
                MessageBox.Show(ex.Message);
            }
        }

        //Boton para dar de baja el registro después de confirmar la operación.
        private void btnDarDeBaja_Click(object sender, EventArgs e)
        {
            try
            {
                negocio.ObtenerCliente(idSeleccionado);
                DialogResult respuesta = MessageBox.Show("¿Dar de baja el cliente?", "Confirmar", MessageBoxButtons.YesNo);
                if (respuesta == DialogResult.Yes)
                {
                    negocio.EliminarCliente(idSeleccionado);
                    idSeleccionado = 0;
                    LimpiarCampos();
                    btnMostrar_Click(sender, e);
                    MessageBox.Show("Cliente dado de baja correctamente.");
                }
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
                MessageBox.Show(ex.Message);
            }
        }

        //Boton para limpiar la captura y quitar la selección actual.
        //Restablece la captura para comenzar otro registro; este botón no elimina filas de la base de
        //datos.
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            idSeleccionado = 0;
            LimpiarCampos();
            txtBuscar.Clear();
            dgvDatos.ClearSelection();
        }

        //Boton para cerrar el formulario.
        //Cierra esta ventana y permite continuar utilizando el formulario principal.
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private string Nombre
        {
            get
            {
                return txtNombre.Text;
            }

            set
            {
                txtNombre.Text = value;
            }
        }

        private string Telefono
        {
            get
            {
                return txtTelefono.Text;
            }

            set
            {
                txtTelefono.Text = value;
            }
        }

        private string Correo
        {
            get
            {
                return txtCorreo.Text;
            }

            set
            {
                txtCorreo.Text = value;
            }
        }

        //Valida la captura antes de crear el objeto Cliente.
        private string Apellidos
        {
            get
            {
                return txtApellidos.Text;
            }

            set
            {
                txtApellidos.Text = value;
            }
        }

        private string Direccion
        {
            get
            {
                return txtDireccion.Text;
            }

            set
            {
                txtDireccion.Text = value;
            }
        }

        //Metodo para validar la captura y muestra los errores junto a los campos.
        private bool ValidarCampos()
        {
            errorProvider1.Clear();
            bool correcto = ValidarPersona();
            if (string.IsNullOrWhiteSpace(txtDireccion.Text))
            {
                errorProvider1.SetError(txtDireccion, "Este dato es obligatorio.");
                correcto = false;
            }

            if (string.IsNullOrWhiteSpace(txtApellidos.Text))
            {
                errorProvider1.SetError(txtApellidos, "Este dato es obligatorio.");
                correcto = false;
            }

            if (string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                errorProvider1.SetError(txtCorreo, "El correo es obligatorio.");
                correcto = false;
            }
            else if (txtCorreo.Text.Contains("@") == false || txtCorreo.Text.Contains(".") == false)
            {
                errorProvider1.SetError(txtCorreo, "El correo no es válido.");
                correcto = false;
            }

            return correcto;
        }

        //Metodo para limpiar los campos y restablece los valores de la captura.
        private void LimpiarCampos()
        {
            LimpiarPersona();
            txtCorreo.Clear();
            txtApellidos.Clear();
            txtDireccion.Clear();
            errorProvider1.Clear();
        }

        //Metodo para validar el nombre y el teléfono capturados en el formulario.
        private bool ValidarPersona()
        {
            bool correcto = true;
            errorProvider1.Clear();
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "El nombre es obligatorio.");
                correcto = false;
            }

            if (txtTelefono.Text.Length != 10)
            {
                errorProvider1.SetError(txtTelefono, "El teléfono debe tener 10 dígitos.");
                correcto = false;
            }
            else
            {
                foreach (char numero in txtTelefono.Text)
                {
                    if (char.IsDigit(numero) == false)
                    {
                        errorProvider1.SetError(txtTelefono, "El teléfono solo admite números.");
                        correcto = false;
                        break;
                    }
                }
            }

            return correcto;
        }

        //Metodo para limpiar los campos de nombre y teléfono.
        private void LimpiarPersona()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            errorProvider1.Clear();
        }


        //Evento para cargar la tabla al abrir la vista sin necesitar el botón Mostrar.
        private void MostrarAlAbrir(object sender, EventArgs e)
        {
            if (datosCargados == false && dgvDatos.Rows.Count == 0)
                btnMostrar_Click(sender, e);
        }

        //Evento para actualizar las coincidencias en cada cambio del texto de búsqueda.
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (datosCargados == false)
            {
                btnMostrar_Click(sender, e);
                return;
            }

            idSeleccionado = 0;
            txtNombre.Clear();
            txtApellidos.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
            FiltrarDatos();
        }

        //Metodo para buscar en todas las columnas sin consultar la base por cada letra.
        //Al vaciar la búsqueda se vuelven a mostrar las filas; nunca se eliminan registros de la base.
        private void FiltrarDatos()
        {
            string busqueda = txtBuscar.Text.Trim().ToLower();
            dgvDatos.CurrentCell = null;
            foreach (DataGridViewRow fila in dgvDatos.Rows)
            {
                string datos = "";
                foreach (DataGridViewCell celda in fila.Cells)
                    datos += Convert.ToString(celda.FormattedValue) + " ";

                fila.Visible = datos.ToLower().Contains(busqueda);
            }

            dgvDatos.ClearSelection();
        }
    }
}
