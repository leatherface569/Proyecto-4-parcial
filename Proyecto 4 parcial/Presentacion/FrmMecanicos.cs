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
        private bool datosCargados = false;
        private bool soloDelMecanico = true;
        //Constructor del formulario que inicializa los controles.
        //InitializeComponent crea los controles; aquí se completan las propiedades necesarias para utilizar
        //la ventana.
        public FrmMecanicos()
        {
            InitializeComponent();
            new LimiteTexto(txtEspecialidad);
            new LimiteTexto(txtNombre);
            new LimiteTexto(txtBuscar);
            new LimiteTexto(txtActividad);

            new LimiteTexto(txtTelefono, 9999999999m, 0);
            new LimiteTexto(txtOrden, int.MaxValue, 0);

            Shown += MostrarAlAbrir;
            dgvDatos.Columns.Add("Id", "Id");
            dgvDatos.Columns.Add("Nombre", "Nombre");
            dgvDatos.Columns.Add("Telefono", "Telefono");
            dgvDatos.Columns.Add("Especialidad", "Especialidad");
            dgvDatos.Columns.Add("Carga", "Órdenes abiertas");
            dgvDatos.Columns.Add("Disponibilidad", "Disponibilidad");
            dgvDatos.Columns["Carga"].HeaderText = "Pendientes";
            dgvDatos.Columns["Carga"].MinimumWidth = 90;
            dgvDatos.Columns["Disponibilidad"].MinimumWidth = 145;
            dgvCarga.Columns.Add("Id", "Orden");
            dgvCarga.Columns.Add("Vehiculo", "Vehículo");
            dgvCarga.Columns.Add("Falla", "Falla");
            dgvCarga.Columns.Add("Estado", "Estado");
            dgvCarga.Columns.Add("Actividad", "Actividad asignada");
            txtActividad.MaxLength = 200;
            dgvDatos.Columns["Id"].FillWeight = 45;
            dgvDatos.Columns["Nombre"].FillWeight = 260;
            dgvDatos.Columns["Telefono"].FillWeight = 150;
            dgvDatos.Columns["Especialidad"].FillWeight = 230;
            dgvDatos.Columns["Telefono"].HeaderText = "Teléfono";
        }

        //Constructor del formulario que recibe el servicio de negocio.
        //Recibe la misma instancia de negocio para conservar el usuario y sus permisos al trabajar en este
        //formulario.
        public FrmMecanicos(TallerServicio servicio) : this()
        {
            negocio = servicio;
            btnGuardar.Enabled = negocio.UsuarioActual.Perfil == "Administrador";
            btnDarDeBaja.Enabled = negocio.UsuarioActual.Perfil == "Administrador";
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
        //Limpia los resultados anteriores y agrega a la tabla los registros que devuelve la capa de
        //negocio.
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            if (sender == btnMostrar)
                txtBuscar.Clear();

            try
            {
                dgvDatos.Rows.Clear();
                idSeleccionado = 0;
                txtOrden.Clear();
                txtActividad.Clear();
                dgvCarga.Rows.Clear();
                lblAsignacion.Text = "Selecciona un mecánico de la tabla.";
                List<FilaReporte> cargas = negocio.DisponibilidadMecanicos();
                foreach (Mecanico registro in negocio.ObtenerMecanicos())
                {
                    AgregarFila(registro, cargas);
                }
                dgvDatos.ClearSelection();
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
                Mecanico registro = negocio.ObtenerMecanico(idSeleccionado);
                Nombre = registro.Nombre;
                Telefono = registro.Telefono;
                Especialidad = registro.Especialidad;
                txtOrden.Clear();
                txtActividad.Clear();
                CargarTrabajo();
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

        //Metodo para actualizar las órdenes del mecánico seleccionado.
        //Muestra las órdenes pendientes del mecánico seleccionado para conocer el trabajo que tiene
        //asignado.
        private void MostrarTrabajo()
        {
            try
            {
                CargarTrabajo();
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
        //Utiliza el Id de una orden ya guardada, el mecánico seleccionado y su actividad para registrar la
        //asignación.
        private void btnAsignar_Click(object sender, EventArgs e)
        {
            try
            {
                errorProvider1.Clear();
                if (idSeleccionado <= 0)
                {
                    errorProvider1.SetError(dgvDatos, "Selecciona un mecánico de la tabla superior.");
                    throw new ArgumentException("Primero selecciona un mecánico de la tabla superior.");
                }
                int ordenId = Convert.ToInt32(txtOrden.Text);
                OrdenServicio orden = negocio.ObtenerOrden(ordenId);
                if (negocio.OrdenCerrada(orden.Estado))
                {
                    errorProvider1.SetError(txtOrden, "Esta orden ya está cerrada.");
                    throw new ArgumentException("La orden " + orden.Id + " está " + orden.Estado +
                        ". Pulsa Ver órdenes y selecciona una orden pendiente.");
                }
                negocio.AsignarMecanico(ordenId, idSeleccionado, txtActividad.Text);
                CargarTrabajo();
                ActualizarDisponibilidad();
                MessageBox.Show("Actividad asignada a la orden " + ordenId + ". Ya aparece en la tabla inferior.");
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
        //Muestra las órdenes del mecánico y su actividad; el filtro permite incluir las cerradas.
        private void CargarTrabajo()
        {
            Mecanico mecanico = negocio.ObtenerMecanico(idSeleccionado);
            soloDelMecanico = true;
            List<OrdenServicio> ordenes = negocio.CargaMecanico(idSeleccionado, chkMostrarTodas.Checked);
            MostrarOrdenes(ordenes);
            lblAsignacion.Text = mecanico.Nombre + ": " + ordenes.Count + " órdenes mostradas.";
        }

        //Llena la tabla inferior y consulta la actividad del mecánico seleccionado en cada orden.
        private void MostrarOrdenes(List<OrdenServicio> ordenes)
        {
            dgvCarga.Rows.Clear();
            foreach (OrdenServicio orden in ordenes)
            {
                string actividad = "Sin asignar a este mecánico";
                if (idSeleccionado > 0)
                {
                    AsignacionMecanico asignacion = negocio.ObtenerAsignacion(orden.Id, idSeleccionado);
                    if (asignacion != null)
                    {
                        actividad = asignacion.ActividadRealizada;
                    }
                }
                dgvCarga.Rows.Add(orden.Id, orden.DatosVehiculo, orden.Descripcion, orden.Estado, actividad);
            }
            dgvCarga.ClearSelection();
        }

        //Muestra las órdenes existentes; las cerradas se consultan, pero no aceptan nuevas asignaciones.
        private void btnMostrarOrdenes_Click(object sender, EventArgs e)
        {
            try
            {
                soloDelMecanico = false;
                List<OrdenServicio> abiertas = new List<OrdenServicio>();
                foreach (OrdenServicio orden in negocio.ObtenerOrdenes())
                {
                    if (chkMostrarTodas.Checked || negocio.OrdenCerrada(orden.Estado) == false)
                    {
                        abiertas.Add(orden);
                    }
                }
                MostrarOrdenes(abiertas);
                lblAsignacion.Text = "Órdenes mostradas: " + abiertas.Count + ". Selecciona una fila.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        //Pasa el Id de la orden elegida a la captura y recupera su actividad si ya está asignada.
        private void dgvCarga_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            txtOrden.Text = dgvCarga.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtActividad.Clear();
            string actividad = Convert.ToString(dgvCarga.Rows[e.RowIndex].Cells[4].Value);
            if (actividad != "Sin asignar a este mecánico")
            {
                txtActividad.Text = actividad;
            }
        }

        //Actualiza los conteos de la tabla superior sin perder el mecánico que se está utilizando.
        private void ActualizarDisponibilidad()
        {
            List<FilaReporte> cargas = negocio.DisponibilidadMecanicos();
            foreach (DataGridViewRow fila in dgvDatos.Rows)
            {
                int id = Convert.ToInt32(fila.Cells[0].Value);
                foreach (FilaReporte carga in cargas)
                {
                    if (carga.Id == id)
                    {
                        fila.Cells[4].Value = carga.Cantidad;
                        fila.Cells[5].Value = carga.Estado;
                    }
                }
            }
        }
        //Al cambiar el filtro, conserva la consulta del mecánico o la lista general de órdenes.
        private void chkMostrarTodas_CheckedChanged(object sender, EventArgs e)
        {
            if (soloDelMecanico && idSeleccionado > 0)
            {
                MostrarTrabajo();
            }
            else
            {
                btnMostrarOrdenes_Click(sender, e);
            }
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
            txtTelefono.Clear();
            txtEspecialidad.Clear();
            txtOrden.Clear();
            txtActividad.Clear();
            dgvCarga.Rows.Clear();
            lblAsignacion.Text = "Selecciona un mecánico de la tabla.";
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
