using System;
using System.Windows.Forms;
using Proyecto_4_parcial.Modelos;
using Proyecto_4_parcial.Negocio;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class FrmMecanicos : Form
    {
        private TallerServicio negocio = new TallerServicio();
        private int idSeleccionado = 0;
        //Constructor del formulario que inicializa los controles.
        public FrmMecanicos()
        {
            InitializeComponent();
            dgvDatos.Columns.Add("Id", "Id");
            dgvDatos.Columns.Add("Nombre", "Nombre");
            dgvDatos.Columns.Add("Telefono", "Telefono");
            dgvDatos.Columns.Add("Especialidad", "Especialidad");
            dgvDatos.Columns.Add("Carga", "Órdenes abiertas");
            dgvDatos.Columns.Add("Disponibilidad", "Disponibilidad");
            dgvDatos.Columns["Carga"].HeaderText = "Órdenes";
            dgvDatos.Columns["Carga"].MinimumWidth = 90;
            dgvDatos.Columns["Disponibilidad"].MinimumWidth = 145;
            dgvCarga.Columns.Add("Id", "Orden");
            dgvCarga.Columns.Add("Vehiculo", "Vehículo");
            dgvCarga.Columns.Add("Falla", "Falla");
            dgvCarga.Columns.Add("Estado", "Estado");
            dgvDatos.Columns["Id"].FillWeight = 45;
            dgvDatos.Columns["Nombre"].FillWeight = 260;
            dgvDatos.Columns["Telefono"].FillWeight = 150;
            dgvDatos.Columns["Especialidad"].FillWeight = 230;
            dgvDatos.Columns["Telefono"].HeaderText = "Teléfono";
        }

        //Constructor del formulario que recibe el servicio de negocio.
        public FrmMecanicos(TallerServicio servicio) : this()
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
                Mecanico registro = new Mecanico(idSeleccionado, Nombre.Trim(), Telefono.Trim(), Especialidad.Trim());
                negocio.GuardarMecanico(registro);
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
                List<FilaReporte> cargas = negocio.DisponibilidadMecanicos();
                foreach (Mecanico registro in negocio.ObtenerMecanicos())
                {
                    AgregarFila(registro, cargas);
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
                Mecanico registro = negocio.ObtenerMecanico(id);
                AgregarFila(registro, negocio.DisponibilidadMecanicos());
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
                Mecanico registro = negocio.ObtenerMecanico(idSeleccionado);
                Nombre = registro.Nombre;
                Telefono = registro.Telefono;
                Especialidad = registro.Especialidad;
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
                negocio.ObtenerMecanico(idSeleccionado);
                DialogResult respuesta = MessageBox.Show("¿Dar de baja el registro?", "Confirmar", MessageBoxButtons.YesNo);
                if (respuesta == DialogResult.Yes)
                {
                    negocio.EliminarMecanico(idSeleccionado);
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

        private string Especialidad
        {
            get
            {
                return txtEspecialidad.Text;
            }

            set
            {
                txtEspecialidad.Text = value;
            }
        }

        //Metodo para validar la captura y muestra los errores junto a los campos.
        private bool ValidarCampos()
        {
            errorProvider1.Clear();
            bool correcto = ValidarPersona();
            if (string.IsNullOrWhiteSpace(txtEspecialidad.Text))
            {
                errorProvider1.SetError(txtEspecialidad, "Este dato es obligatorio.");
                correcto = false;
            }

            return correcto;
        }

        //Metodo para limpiar los campos y restablece los valores de la captura.
        private void LimpiarCampos()
        {
            txtOrden.Clear();
            txtActividad.Clear();
            dgvCarga.Rows.Clear();
            LimpiarPersona();
            txtEspecialidad.Clear();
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
                    if (!char.IsDigit(numero))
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

        //Metodo para agregar el mecánico a la tabla con su disponibilidad y carga de trabajo.
        private void AgregarFila(Mecanico mecanico, List<FilaReporte> cargas)
        {
            int cantidad = 0;
            string disponibilidad = "Disponible";
            foreach (FilaReporte carga in cargas)
            {
                if (carga.Id == mecanico.Id)
                {
                    cantidad = carga.Cantidad;
                    disponibilidad = carga.Estado;
                }
            }

            dgvDatos.Rows.Add(mecanico.Id, mecanico.Nombre, mecanico.Telefono, mecanico.Especialidad, cantidad, disponibilidad);
        }

        //Boton para consultar las órdenes abiertas del mecánico seleccionado.
        private void btnCarga_Click(object sender, EventArgs e)
        {
            try
            {
                negocio.ObtenerMecanico(idSeleccionado);
                dgvCarga.Rows.Clear();
                foreach (OrdenServicio orden in negocio.CargaMecanico(idSeleccionado))
                    dgvCarga.Rows.Add(orden.Id, orden.DatosVehiculo, orden.Descripcion, orden.Estado);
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

        //Boton para asignar el registro seleccionado a la orden indicada.
        private void btnAsignar_Click(object sender, EventArgs e)
        {
            try
            {
                negocio.AsignarMecanico(Convert.ToInt32(txtOrden.Text), idSeleccionado, txtActividad.Text);
                MessageBox.Show("Mecánico asignado.");
                btnCarga_Click(sender, e);
            }
            catch (FormatException)
            {
                MessageBox.Show("Escribe un ID de orden válido, solo con números.");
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
    }
}
