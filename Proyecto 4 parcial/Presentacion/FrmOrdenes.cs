using Proyecto_4_parcial.Modelos;
using Proyecto_4_parcial.Negocio;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class FrmOrdenes : Form
    {
        private TallerServicio negocio = new TallerServicio();
        private int idSeleccionado = 0;
        private List<DetalleOrdenServicio> detalles = new List<DetalleOrdenServicio>();

        public FrmOrdenes()
        {
            InitializeComponent();
            dgvDatos.Columns.Add("Id", "Id");
            dgvDatos.Columns.Add("ClienteId", "Id cliente");
            dgvDatos.Columns.Add("VehiculoId", "Id vehículo");
            dgvDatos.Columns.Add("MecanicoId", "Id mecánico");
            dgvDatos.Columns.Add("Fecha", "Fecha");
            dgvDatos.Columns.Add("Descripcion", "Motivo de ingreso");
            dgvDatos.Columns.Add("Estado", "Estado");
            dgvDatos.Columns.Add("Total", "Total");
            dgvDatos.Columns[7].DefaultCellStyle.Format = "C2";
            dgvDetalle.Columns.Add("ServicioId", "Id servicio");
            dgvDetalle.Columns.Add("Nombre", "Servicio");
            dgvDetalle.Columns.Add("Cantidad", "Cantidad");
            dgvDetalle.Columns.Add("Precio", "Precio");
            dgvDetalle.Columns.Add("Subtotal", "Subtotal");
            dgvDetalle.Columns[3].DefaultCellStyle.Format = "C2";
            dgvDetalle.Columns[4].DefaultCellStyle.Format = "C2";
            cmbEstado.Items.Add("Pendiente");
            cmbEstado.Items.Add("En proceso");
            cmbEstado.Items.Add("Terminado");
            cmbEstado.SelectedIndex = 0;
        }

        public FrmOrdenes(TallerServicio servicio) : this()
        {
            negocio = servicio;
            CargarDatos();
        }

        private void CargarDatos()
        {
            ucOrden1.CargarDatos(negocio.ObtenerClientes(), negocio.ObtenerVehiculos(), negocio.ObtenerMecanicos());
            cmbServicio.Items.Clear();
            foreach (Servicio servicio in negocio.ObtenerServicios()) cmbServicio.Items.Add(servicio);
        }

        private void btnAgregarServicio_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            try
            {
                if (cmbServicio.SelectedIndex < 0)
                {
                    errorProvider1.SetError(cmbServicio, "Selecciona un servicio.");
                    return;
                }
                int cantidad = Convert.ToInt32(txtCantidad.Text);
                if (cantidad <= 0) throw new ArgumentException("La cantidad debe ser mayor que cero.");
                Servicio servicio = (Servicio)cmbServicio.SelectedItem;
                foreach (DetalleOrdenServicio detalle in detalles)
                {
                    if (detalle.ServicioId == servicio.Id)
                        throw new ArgumentException("El servicio ya está agregado. Quítalo para cambiar la cantidad.");
                }
                DetalleOrdenServicio nuevo = new DetalleOrdenServicio(servicio.Id, servicio.Nombre, cantidad, servicio.Precio);
                detalles.Add(nuevo);
                MostrarDetalle();
            }
            catch (Exception ex)
            {
                errorProvider1.SetError(txtCantidad, ex.Message);
                MessageBox.Show(ex.Message);
            }
        }

        private void btnQuitarServicio_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDetalle.SelectedRows.Count == 0) throw new ArgumentException("Selecciona un servicio de la tabla.");
                int id = Convert.ToInt32(dgvDetalle.SelectedRows[0].Cells[0].Value);
                for (int i = 0; i < detalles.Count; i++)
                {
                    if (detalles[i].ServicioId == id)
                    {
                        detalles.RemoveAt(i);
                        break;
                    }
                }
                MostrarDetalle();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void MostrarDetalle()
        {
            dgvDetalle.Rows.Clear();
            decimal total = 0;
            foreach (DetalleOrdenServicio detalle in detalles)
            {
                dgvDetalle.Rows.Add(detalle.ServicioId, detalle.Nombre, detalle.Cantidad, detalle.Precio, detalle.Subtotal);
                total += detalle.Subtotal;
            }
            lblTotal.Text = "Total: " + total.ToString("C2");
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ucOrden1.ValidarCampos()) return;
            try
            {
                List<DetalleOrdenServicio> servicios = new List<DetalleOrdenServicio>();
                foreach (DetalleOrdenServicio detalle in detalles)
                    servicios.Add(new DetalleOrdenServicio(detalle.ServicioId, detalle.Nombre, detalle.Cantidad, detalle.Precio));
                OrdenServicio orden = new OrdenServicio(idSeleccionado, ucOrden1.ClienteId, ucOrden1.VehiculoId,
                    ucOrden1.MecanicoId, ucOrden1.Fecha, ucOrden1.Descripcion.Trim(), servicios);
                negocio.GuardarOrden(orden);
                MessageBox.Show("Orden guardada correctamente.");
                Limpiar();
                dgvDatos.Rows.Clear();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            dgvDatos.Rows.Clear();
            foreach (OrdenServicio orden in negocio.ObtenerOrdenes())
            {
                dgvDatos.Rows.Add(orden.Id, orden.ClienteId, orden.VehiculoId, orden.MecanicoId,
                    orden.Fecha.ToShortDateString(), orden.Descripcion, orden.Estado, orden.Total);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(txtBuscar.Text);
                OrdenServicio orden = negocio.ObtenerOrden(id);
                dgvDatos.Rows.Clear();
                dgvDatos.Rows.Add(orden.Id, orden.ClienteId, orden.VehiculoId, orden.MecanicoId,
                    orden.Fecha.ToShortDateString(), orden.Descripcion, orden.Estado, orden.Total);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void dgvDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                idSeleccionado = Convert.ToInt32(dgvDatos.Rows[e.RowIndex].Cells[0].Value);
                OrdenServicio orden = negocio.ObtenerOrden(idSeleccionado);
                ucOrden1.ClienteId = orden.ClienteId;
                ucOrden1.VehiculoId = orden.VehiculoId;
                ucOrden1.MecanicoId = orden.MecanicoId;
                ucOrden1.Fecha = orden.Fecha;
                ucOrden1.Descripcion = orden.Descripcion;
                cmbEstado.SelectedItem = orden.Estado;
                detalles.Clear();
                foreach (DetalleOrdenServicio detalle in orden.Servicios)
                    detalles.Add(new DetalleOrdenServicio(detalle.ServicioId, detalle.Nombre, detalle.Cantidad, detalle.Precio));
                MostrarDetalle();
                bool editable = orden.Estado != "Terminado";
                ucOrden1.Enabled = editable;
                panelServicios.Enabled = editable;
                btnGuardar.Enabled = editable;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnCambiarEstado_Click(object sender, EventArgs e)
        {
            try
            {
                negocio.CambiarEstadoOrden(idSeleccionado, cmbEstado.Text);
                MessageBox.Show("Estado actualizado correctamente.");
                Limpiar();
                btnMostrar_Click(sender, e);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void Limpiar()
        {
            idSeleccionado = 0;
            ucOrden1.Enabled = true;
            panelServicios.Enabled = true;
            btnGuardar.Enabled = true;
            ucOrden1.Limpiar();
            detalles.Clear();
            cmbServicio.SelectedIndex = -1;
            txtCantidad.Text = "1";
            txtBuscar.Clear();
            cmbEstado.SelectedIndex = 0;
            errorProvider1.Clear();
            MostrarDetalle();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
            CargarDatos();
        }

        private void btnCerrar_Click(object sender, EventArgs e) { Close(); }
    }
}
