using Proyecto_4_parcial.Modelos;
using Proyecto_4_parcial.Negocio;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class FrmConsultaOrdenes : Form
    {
        private TallerServicio negocio = new TallerServicio();
        private int idSeleccionado = 0;
        private bool datosCargados = false;
        //Constructor del formulario que inicializa los controles.
        //InitializeComponent crea los controles; aquí se completan las propiedades necesarias para utilizar
        //la ventana.
        public FrmConsultaOrdenes()
        {
            InitializeComponent();
            new LimiteTexto(txtBuscar);

            new LimiteTexto(txtPago, 99999999.99m, 2);

            Shown += MostrarAlAbrir;
            dgvDetalle.Columns.Add("Tipo", "Tipo");
            dgvDetalle.Columns.Add("Descripcion", "Descripción");
            dgvDetalle.Columns.Add("Cantidad", "Cantidad");
            dgvDetalle.Columns.Add("Precio", "Precio / importe");
            dgvDetalle.Columns.Add("Subtotal", "Subtotal");
            dgvDatos.Columns.Add("Id", "Id");
            dgvDatos.Columns.Add("ClienteId", "Id cliente");
            dgvDatos.Columns.Add("VehiculoId", "Id vehículo");
            dgvDatos.Columns.Add("MecanicoId", "Id mecánico");
            dgvDatos.Columns.Add("Fecha", "Fecha");
            dgvDatos.Columns.Add("Descripcion", "Motivo de ingreso");
            dgvDatos.Columns.Add("Estado", "Estado");
            dgvDatos.Columns.Add("Total", "Total");
            dgvDatos.Columns[7].DefaultCellStyle.Format = "C2";
            dgvDatos.Columns["Id"].FillWeight = 45;
            dgvDatos.Columns["ClienteId"].FillWeight = 190;
            dgvDatos.Columns["VehiculoId"].FillWeight = 220;
            dgvDatos.Columns["MecanicoId"].FillWeight = 150;
            dgvDatos.Columns["Fecha"].FillWeight = 100;
            dgvDatos.Columns["Descripcion"].FillWeight = 190;
            dgvDatos.Columns["Estado"].FillWeight = 120;
            dgvDatos.Columns["Total"].FillWeight = 115;
            dgvDatos.Columns["ClienteId"].HeaderText = "Cliente";
            dgvDatos.Columns["VehiculoId"].HeaderText = "Vehículo";
            dgvDatos.Columns["MecanicoId"].HeaderText = "Mecánico";
            dgvDatos.Columns["Fecha"].MinimumWidth = 115;
            dgvDatos.Columns["Estado"].MinimumWidth = 135;
            dgvDatos.Columns["Total"].MinimumWidth = 110;
            cmbEstado.Items.Add("Recibida");
            cmbEstado.Items.Add("En revision");
            cmbEstado.Items.Add("En reparacion");
            cmbEstado.Items.Add("Terminada");
            cmbEstado.Items.Add("Entregada");
            cmbEstado.Items.Add("Cancelada");
            btnVerCaptura.Enabled = false;
            btnCambiarEstado.Enabled = false;
        }

        //Constructor del formulario que recibe el servicio de negocio.
        //Recibe la misma instancia de negocio para conservar el usuario y sus permisos al trabajar en este
        //formulario.
        public FrmConsultaOrdenes(TallerServicio servicio) : this()
        {
            negocio = servicio;
        }

        //Metodo para cargar la orden seleccionada para consultar sus datos.
        public void CargarOrden(int id)
        {
            OrdenServicio orden = negocio.ObtenerOrden(id);
            LimpiarSeleccion();
            dgvDatos.Rows.Clear();
            dgvDatos.Rows.Add(orden.Id, orden.NombreCliente, orden.DatosVehiculo, orden.NombreMecanico, orden.Fecha.ToShortDateString(), orden.Descripcion, orden.Estado, orden.Total);
            dgvDatos_CellClick(this, new DataGridViewCellEventArgs(0, 0));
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
                LimpiarSeleccion();
                dgvDatos.Rows.Clear();
                foreach (OrdenServicio orden in negocio.ObtenerOrdenes())
                {
                    dgvDatos.Rows.Add(orden.Id, orden.NombreCliente, orden.DatosVehiculo, orden.NombreMecanico, orden.Fecha.ToShortDateString(), orden.Descripcion, orden.Estado, orden.Total);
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
                OrdenServicio orden = negocio.ObtenerOrden(idSeleccionado);
                lblSeleccion.Text = "Orden #" + orden.Id + " · Estado actual: " + orden.Estado;
                cmbEstado.SelectedItem = orden.Estado;
                btnVerCaptura.Enabled = true;
                btnCambiarEstado.Enabled = orden.Estado != "Entregada" && orden.Estado != "Cancelada";
                btnDetalle_Click(sender, e);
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

        //Boton para abrir la captura de la orden seleccionada.
        private void btnVerCaptura_Click(object sender, EventArgs e)
        {
            try
            {
                FrmOrdenes formulario = new FrmOrdenes(negocio);
                try
                {
                    formulario.CargarOrden(idSeleccionado);
                }
                catch
                {
                    formulario.Dispose();
                    throw;
                }

                if (MdiParent == null)
                {
                    //El detalle abierto desde reportes es modal; la edición debe abrirse sobre él.
                    using (formulario)
                    {
                        formulario.StartPosition = FormStartPosition.CenterParent;
                        formulario.ShowDialog(this);
                    }

                    CargarOrden(idSeleccionado);
                    return;
                }

                formulario.MdiParent = MdiParent;
                formulario.Show();
                formulario.Activate();
                Close();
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

        //Metodo para quita la orden seleccionada y limpia sus detalles y el importe del pago.
        //Quita la orden anterior de la captura para evitar registrar trabajo en una selección que ya
        //cambió.
        private void LimpiarSeleccion()
        {
            idSeleccionado = 0;
            lblSeleccion.Text = "Selecciona una orden.";
            dgvDetalle.Rows.Clear();
            txtPago.Clear();
            lblSaldo.Text = "Selecciona una orden para ver el saldo.";
            btnPago.Enabled = false;
            txtPago.Enabled = false;
            cmbEstado.SelectedIndex = -1;
            btnVerCaptura.Enabled = false;
            btnCambiarEstado.Enabled = false;
        }

        //Boton para limpiar la búsqueda, la tabla y la orden seleccionada.
        //Restablece la captura para comenzar otro registro; este botón no elimina filas de la base de
        //datos.
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            dgvDatos.Rows.Clear();
            datosCargados = false;
            LimpiarSeleccion();
        }

        //Boton para cambiar el estado y actualizar la consulta de órdenes.
        //Solicita a negocio la transición de la orden; una excepción impide continuar si el cambio no está
        //permitido.
        private void btnCambiarEstado_Click(object sender, EventArgs e)
        {
            try
            {
                negocio.CambiarEstadoOrden(idSeleccionado, cmbEstado.Text);
                MessageBox.Show("Estado actualizado correctamente.");
                LimpiarSeleccion();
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

        //Boton para cerrar el formulario.
        //Cierra esta ventana y permite continuar utilizando el formulario principal.
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        //Boton para mostrar los servicios, refacciones, mecánicos y pagos de la orden.
        private void btnDetalle_Click(object sender, EventArgs e)
        {
            try
            {
                OrdenServicio orden = negocio.ObtenerOrden(idSeleccionado);
                dgvDetalle.Rows.Clear();
                dgvDetalle.Columns.Clear();
                dgvDetalle.Columns.Add("Tipo", "Tipo");
                dgvDetalle.Columns.Add("Descripcion", "Descripción");
                dgvDetalle.Columns.Add("Cantidad", "Cantidad");
                dgvDetalle.Columns.Add("Precio", "Precio / importe");
                dgvDetalle.Columns.Add("Subtotal", "Subtotal");
                dgvDetalle.Columns[3].DefaultCellStyle.Format = "C2";
                dgvDetalle.Columns[4].DefaultCellStyle.Format = "C2";
                foreach (DetalleOrdenServicio detalle in orden.Servicios)
                    dgvDetalle.Rows.Add("Servicio", detalle.Nombre, detalle.Cantidad, detalle.Precio, detalle.Subtotal);
                foreach (OrdenRefaccion detalle in negocio.RefaccionesOrden(idSeleccionado))
                    dgvDetalle.Rows.Add("Refacción", detalle.NombreRefaccion, detalle.Cantidad, detalle.PrecioUnitario, detalle.Cantidad * detalle.PrecioUnitario);
                foreach (AsignacionMecanico asignacion in negocio.MecanicosOrden(idSeleccionado))
                    dgvDetalle.Rows.Add("Mecánico", asignacion.NombreMecanico + " · " + asignacion.ActividadRealizada, null, null, null);
                decimal pagado = 0;
                foreach (Pago pago in negocio.PagosOrden(idSeleccionado))
                {
                    pagado += pago.Importe;
                    dgvDetalle.Rows.Add("Pago", pago.Fecha.ToShortDateString(), 1, pago.Importe, pago.Importe);
                }

                decimal saldo = orden.Total - pagado;
                if (orden.Estado == "Cancelada")
                {
                    saldo = 0;
                }

                btnPago.Enabled = saldo > 0 && orden.Estado != "Cancelada";
                txtPago.Enabled = btnPago.Enabled;

                lblSaldo.Text = "Total: " + orden.Total.ToString("C2") + " · Pagado: " + pagado.ToString("C2") + " · Saldo: " + saldo.ToString("C2");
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

        //Boton para mostrar el historial del registro seleccionado.
        private void btnHistorial_Click(object sender, EventArgs e)
        {
            try
            {
                List<HistorialEstadoOrden> historial = negocio.HistorialOrden(idSeleccionado);
                dgvDetalle.Rows.Clear();
                dgvDetalle.Columns.Clear();
                dgvDetalle.Columns.Add("Fecha", "Fecha del cambio");
                dgvDetalle.Columns.Add("Anterior", "Estado anterior");
                dgvDetalle.Columns.Add("Nuevo", "Estado nuevo");
                dgvDetalle.Columns.Add("Usuario", "Usuario");
                dgvDetalle.Columns.Add("Observaciones", "Observaciones");
                dgvDetalle.Columns[0].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                foreach (HistorialEstadoOrden cambio in historial)
                    dgvDetalle.Rows.Add(cambio.FechaCambio, cambio.EstadoAnterior, cambio.EstadoNuevo, cambio.UsuarioCambio, cambio.Observaciones);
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

        //Boton para registrar el pago y actualizar el saldo de la orden.
        //Lee el importe para registrar un abono; SQL Server comprueba las reglas del pago y el saldo de la
        //orden.
        private void btnPago_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            decimal importe;
            if (idSeleccionado == 0)
                errorProvider1.SetError(dgvDatos, "Selecciona una orden.");
            if (decimal.TryParse(txtPago.Text, out importe) == false || importe <= 0)
                errorProvider1.SetError(txtPago, "Escribe un importe mayor que cero.");
            if (errorProvider1.HasErrors)
                return;
            try
            {
                negocio.RegistrarPago(idSeleccionado, Convert.ToDecimal(txtPago.Text));
                MessageBox.Show("Pago registrado.");
                txtPago.Clear();
                btnDetalle_Click(sender, e);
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

            LimpiarSeleccion();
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
