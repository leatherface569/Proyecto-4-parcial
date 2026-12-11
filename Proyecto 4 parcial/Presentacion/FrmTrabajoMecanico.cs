using Proyecto_4_parcial.Modelos;
using Proyecto_4_parcial.Negocio;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class FrmTrabajoMecanico : Form
    {
        private TallerServicio negocio = new TallerServicio();
        //Constructor del formulario que inicializa los controles.
        //InitializeComponent crea los controles; aquí se completan las propiedades necesarias para utilizar
        //la ventana.
        public FrmTrabajoMecanico()
        {
            InitializeComponent();
            new LimiteTexto(txtDiagnostico);
            new LimiteTexto(txtActividad);

            new LimiteTexto(txtHoras, 999.99m, 2);

            txtDiagnostico.MaxLength = 200;
            txtActividad.MaxLength = 200;
            dgvDatos.Columns.Add("Id", "Orden");
            dgvDatos.Columns.Add("Vehiculo", "Vehículo");
            dgvDatos.Columns.Add("Falla", "Falla");
            dgvDatos.Columns.Add("Estado", "Estado");
            dgvDatos.Columns.Add("Entrega", "Entrega estimada");
            dgvDatos.CellClick += dgvDatos_CellClick;
            cmbMecanico.SelectedIndexChanged += cmbMecanico_SelectedIndexChanged;
        }

        private int ordenSeleccionada;
        //Evento para mostrar las órdenes del mecánico elegido y limpiar la selección anterior.
        private void cmbMecanico_SelectedIndexChanged(object sender, EventArgs e)
        {
            LimpiarSeleccion();
            if (cmbMecanico.SelectedIndex >= 0)
                MostrarOrdenes();
        }

        //Metodo para limpiar la orden y los datos del trabajo anterior.
        //Quita la orden anterior de la captura para evitar registrar trabajo en una selección que ya
        //cambió.
        private void LimpiarSeleccion()
        {
            ordenSeleccionada = 0;
            dgvDatos.Rows.Clear();
            txtDiagnostico.Clear();
            txtActividad.Clear();
            txtHoras.Text = "0";
            lblOrden.Text = "Selecciona una orden de la tabla.";
        }

        //Constructor del formulario que recibe el servicio de negocio.
        //Recibe la misma instancia de negocio para conservar el usuario y sus permisos al trabajar en este
        //formulario.
        public FrmTrabajoMecanico(TallerServicio servicio) : this()
        {
            negocio = servicio;
            if (negocio.UsuarioActual.Perfil == "Administrador")
            {
                foreach (Mecanico mecanico in negocio.ObtenerMecanicos())
                {
                    cmbMecanico.Items.Add(mecanico);
                }
            }
            else
            {
                cmbMecanico.Items.Add(negocio.ObtenerMiMecanico());
            }

            if (cmbMecanico.Items.Count > 0)
                cmbMecanico.SelectedIndex = 0;
        }

        //Metodo para consultar las órdenes del mecánico y mostrarlas en la tabla.
        //Limpia los resultados anteriores y agrega a la tabla los registros que devuelve la capa de
        //negocio.
        private void MostrarOrdenes()
        {
            try
            {
                if (cmbMecanico.SelectedIndex < 0)
                    throw new ArgumentException("Selecciona un mecánico.");
                LimpiarSeleccion();
                Mecanico mecanico = (Mecanico)cmbMecanico.SelectedItem;
                foreach (OrdenServicio orden in negocio.CargaMecanico(mecanico.Id))
                {
                    dgvDatos.Rows.Add(orden.Id, orden.DatosVehiculo, orden.Descripcion, orden.Estado, orden.FechaEstimadaEntrega);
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
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        //Boton para guardar el diagnóstico, las horas y la actividad de la orden seleccionada.
        //Obtiene los valores capturados y llama a la capa de negocio; los catch muestran el problema si no
        //se completa la operación.
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            if (cmbMecanico.SelectedIndex < 0)
                errorProvider1.SetError(cmbMecanico, "Selecciona un mecánico.");
            if (ordenSeleccionada == 0)
                errorProvider1.SetError(dgvDatos, "Selecciona una orden.");
            if (string.IsNullOrWhiteSpace(txtDiagnostico.Text))
                errorProvider1.SetError(txtDiagnostico, "Escribe el diagnóstico.");
            if (string.IsNullOrWhiteSpace(txtActividad.Text))
                errorProvider1.SetError(txtActividad, "Escribe la actividad.");
            decimal horas;
            if (decimal.TryParse(txtHoras.Text, out horas) == false || horas < 0 || horas > 9999)
                errorProvider1.SetError(txtHoras, "Escribe horas entre 0 y 999.99.");
            if (errorProvider1.HasErrors)
                return;
            try
            {
                Mecanico mecanico = (Mecanico)cmbMecanico.SelectedItem;
                negocio.GuardarTrabajo(ordenSeleccionada, mecanico.Id, txtDiagnostico.Text, horas, txtActividad.Text);
                MessageBox.Show("Trabajo guardado.");
                MostrarOrdenes();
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
        //Lee el Id de la fila seleccionada y carga sus datos para consultarlos o modificarlos sin crear
        //otro registro.
        private void dgvDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            try
            {
                ordenSeleccionada = Convert.ToInt32(dgvDatos.Rows[e.RowIndex].Cells[0].Value);
                Mecanico mecanico = (Mecanico)cmbMecanico.SelectedItem;
                int mecanicoId = mecanico.Id;
                foreach (OrdenServicio orden in negocio.CargaMecanico(mecanicoId))
                {
                    if (orden.Id == ordenSeleccionada)
                    {
                        txtDiagnostico.Text = orden.Diagnostico;
                    }
                }

                AsignacionMecanico asignacion = negocio.ObtenerAsignacion(ordenSeleccionada, mecanicoId);
                txtHoras.Text = "0";
                txtActividad.Clear();
                if (asignacion != null)
                {
                    txtHoras.Text = asignacion.HorasTrabajadas.ToString();
                    txtActividad.Text = asignacion.ActividadRealizada;
                }

                lblOrden.Text = "Orden #" + ordenSeleccionada;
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

        //Boton para cerrar el formulario.
        //Cierra esta ventana y permite continuar utilizando el formulario principal.
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
