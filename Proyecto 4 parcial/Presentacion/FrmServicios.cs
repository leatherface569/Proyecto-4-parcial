using System;
using System.Windows.Forms;
using Proyecto_4_parcial.Modelos;
using Proyecto_4_parcial.Negocio;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class FrmServicios : Form
    {
        private TallerServicio negocio = new TallerServicio();
        private int idSeleccionado = 0;
        //Constructor del formulario que inicializa los controles.
        public FrmServicios()
        {
            InitializeComponent();
            dgvDatos.Columns.Add("Id", "Id");
            dgvDatos.Columns.Add("Nombre", "Nombre");
            dgvDatos.Columns.Add("Descripcion", "Descripcion");
            dgvDatos.Columns.Add("Precio", "Precio");
            dgvDatos.Columns.Add("Duracion", "Duración (minutos)");
            dgvDatos.Columns["Id"].FillWeight = 45;
            dgvDatos.Columns["Nombre"].FillWeight = 260;
            dgvDatos.Columns["Descripcion"].FillWeight = 330;
            dgvDatos.Columns["Precio"].FillWeight = 120;
            dgvDatos.Columns["Duracion"].FillWeight = 150;
            dgvDatos.Columns["Precio"].DefaultCellStyle.Format = "C2";
            dgvDatos.Columns["Descripcion"].HeaderText = "Descripción";
            dgvDatos.Columns.Add("Activo", "Activo");
        }

        //Constructor del formulario que recibe el servicio de negocio.
        public FrmServicios(TallerServicio servicio) : this()
        {
            negocio = servicio;
            btnGuardar.Enabled = negocio.UsuarioActual.Perfil == "Administrador";
            btnDarDeBaja.Enabled = negocio.UsuarioActual.Perfil == "Administrador";
        }

        //Boton para validar y guardar los datos capturados.
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;
            try
            {
                Servicio registro = new Servicio(idSeleccionado, Nombre.Trim(), Descripcion.Trim(), Convert.ToDecimal(Precio));
                registro.DuracionEstimadaMinutos = Convert.ToInt32(Duracion);
                negocio.GuardarServicio(registro);
                MessageBox.Show("Registro guardado correctamente.");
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
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            try
            {
                dgvDatos.Rows.Clear();
                foreach (Servicio registro in negocio.ObtenerServicios())
                {
                    dgvDatos.Rows.Add(registro.Id, registro.Nombre, registro.Descripcion, registro.Precio, registro.DuracionEstimadaMinutos, registro.Activo);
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

        //Boton para buscar el registro y mostrar el resultado en la tabla.
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvDatos.Rows.Clear();
            try
            {
                int id = Convert.ToInt32(txtBuscar.Text);
                Servicio registro = negocio.ObtenerServicio(id);
                dgvDatos.Rows.Add(registro.Id, registro.Nombre, registro.Descripcion, registro.Precio, registro.DuracionEstimadaMinutos, registro.Activo);
            }
            catch (FormatException)
            {
                MessageBox.Show("Escribe un ID válido, solo con números.");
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

        //Evento para cargar los datos del registro seleccionado en la tabla.
        private void dgvDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            try
            {
                idSeleccionado = Convert.ToInt32(dgvDatos.Rows[e.RowIndex].Cells[0].Value);
                Servicio registro = negocio.ObtenerServicio(idSeleccionado);
                Nombre = registro.Nombre;
                Descripcion = registro.Descripcion;
                Precio = registro.Precio.ToString();
                Duracion = registro.DuracionEstimadaMinutos.ToString();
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
                negocio.ObtenerServicio(idSeleccionado);
                DialogResult respuesta = MessageBox.Show("¿Dar de baja el registro?", "Confirmar", MessageBoxButtons.YesNo);
                if (respuesta == DialogResult.Yes)
                {
                    negocio.EliminarServicio(idSeleccionado);
                    idSeleccionado = 0;
                    LimpiarCampos();
                    btnMostrar_Click(sender, e);
                    MessageBox.Show("Registro dado de baja correctamente.");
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
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            idSeleccionado = 0;
            LimpiarCampos();
            txtBuscar.Clear();
            dgvDatos.ClearSelection();
        }

        //Boton para cerrar el formulario.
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

        private string Descripcion
        {
            get
            {
                return txtDescripcion.Text;
            }

            set
            {
                txtDescripcion.Text = value;
            }
        }

        private string Precio
        {
            get
            {
                return txtPrecio.Text;
            }

            set
            {
                txtPrecio.Text = value;
            }
        }

        private string Duracion
        {
            get
            {
                return txtDuracion.Text;
            }

            set
            {
                txtDuracion.Text = value;
            }
        }

        //Metodo para validar la captura y muestra los errores junto a los campos.
        private bool ValidarCampos()
        {
            bool correcto = true;
            errorProvider1.Clear();
            try
            {
                int minutos = Convert.ToInt32(txtDuracion.Text);
                if (minutos <= 0)
                    throw new ArgumentException();
            }
            catch (Exception)
            {
                errorProvider1.SetError(txtDuracion, "Escribe una duración en minutos mayor que cero.");
                correcto = false;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "Este dato es obligatorio.");
                correcto = false;
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                errorProvider1.SetError(txtDescripcion, "Este dato es obligatorio.");
                correcto = false;
            }

            try
            {
                decimal precio = Convert.ToDecimal(txtPrecio.Text);
                if (precio <= 0)
                    throw new ArgumentException("El precio debe ser mayor que cero.");
            }
            catch (Exception)
            {
                errorProvider1.SetError(txtPrecio, "Escribe un precio mayor que cero.");
                correcto = false;
            }

            return correcto;
        }

        //Metodo para limpiar los campos y restablece los valores de la captura.
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtPrecio.Clear();
            txtDuracion.Clear();
            errorProvider1.Clear();
        }
    }
}
