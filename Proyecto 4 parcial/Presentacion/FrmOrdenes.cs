using Proyecto_4_parcial.Modelos;
using Proyecto_4_parcial.Negocio;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class FrmOrdenes : Form
    {
        private TallerServicio negocio = new TallerServicio();
        private int idSeleccionado = 0;
        private decimal totalRefacciones = 0;
        private List<DetalleOrdenServicio> detalles = new List<DetalleOrdenServicio>();
        //Constructor del formulario que inicializa los controles.
        //InitializeComponent crea los controles; aquí se completan las propiedades necesarias para utilizar
        //la ventana.
        public FrmOrdenes()
        {
            InitializeComponent();
            new LimiteTexto(txtDescripcion);
            new LimiteTexto(txtDiagnostico);

            new LimiteTexto(txtKilometraje, int.MaxValue, 0);
            new LimiteTexto(txtCantidad, int.MaxValue, 0);

            dgvDetalle.Columns.Add("ServicioId", "Id servicio");
            dgvDetalle.Columns.Add("Nombre", "Servicio");
            dgvDetalle.Columns.Add("Cantidad", "Cantidad");
            dgvDetalle.Columns.Add("Precio", "Precio");
            dgvDetalle.Columns.Add("Subtotal", "Subtotal");
            dgvDetalle.Columns.Add("Descuento", "Descuento");
            dgvDetalle.Columns[3].DefaultCellStyle.Format = "C2";
            dgvDetalle.Columns[4].DefaultCellStyle.Format = "C2";
            dgvDetalle.Columns[5].DefaultCellStyle.Format = "C2";
        }

        //Constructor del formulario que recibe el servicio de negocio.
        //Recibe la misma instancia de negocio para conservar el usuario y sus permisos al trabajar en este
        //formulario.
        public FrmOrdenes(TallerServicio servicio) : this()
        {
            negocio = servicio;
            CargarDatos();
        }

        //Metodo para cargar los clientes, vehículos y mecánicos en los controles de la orden.
        private void CargarDatos()
        {
            CargarDatos(negocio.ObtenerClientes(), negocio.ObtenerVehiculos(), negocio.ObtenerMecanicos());
            cmbServicio.Items.Clear();
            foreach (Servicio servicio in negocio.ObtenerServicios())
                cmbServicio.Items.Add(servicio);
        }

        //Boton para agregar el servicio seleccionado al detalle de la orden.
        //Agrega el servicio a la lista de captura de la orden; todavía debe guardarse la orden para
        //conservarlo en la base.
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
                if (cantidad <= 0)
                    throw new ArgumentException("La cantidad debe ser mayor que cero.");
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
            catch (FormatException)
            {
                MessageBox.Show("Escribe una cantidad válida, solo con números.");
            }
            catch (OverflowException)
            {
                MessageBox.Show("El número es demasiado grande. Escribe uno dentro del rango permitido.");
            }
            catch (Exception ex)
            {
                errorProvider1.SetError(txtCantidad, ex.Message);
                MessageBox.Show(ex.Message);
            }
        }

        //Boton para quitar el servicio seleccionado de la captura.
        //Retira el servicio seleccionado de la captura y vuelve a calcular el detalle mostrado.
        private void btnQuitarServicio_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDetalle.SelectedRows.Count == 0)
                    throw new ArgumentException("Selecciona un servicio de la tabla.");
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

        //Metodo para mostrar los servicios capturados y actualiza el total de la orden.
        private void MostrarDetalle()
        {
            dgvDetalle.Rows.Clear();
            decimal total = totalRefacciones;
            foreach (DetalleOrdenServicio detalle in detalles)
            {
                dgvDetalle.Rows.Add(detalle.ServicioId, detalle.Nombre, detalle.Cantidad, detalle.Precio, detalle.Subtotal, detalle.Descuento);
                total += detalle.Subtotal;
            }

            lblTotal.Text = "Total: " + total.ToString("C2");
            lblRefacciones.Text = "Refacciones incluidas: " + totalRefacciones.ToString("C2");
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
                List<DetalleOrdenServicio> servicios = new List<DetalleOrdenServicio>();
                foreach (DetalleOrdenServicio detalle in detalles)
                {
                    DetalleOrdenServicio copia = new DetalleOrdenServicio(detalle.ServicioId, detalle.Nombre, detalle.Cantidad, detalle.Precio);
                    copia.Descuento = detalle.Descuento;
                    copia.Observaciones = detalle.Observaciones;
                    servicios.Add(copia);
                }

                OrdenServicio orden = new OrdenServicio(idSeleccionado, ClienteId, VehiculoId, MecanicoId, Fecha, Descripcion.Trim(), servicios);
                orden.FechaEstimadaEntrega = FechaEstimadaEntrega;
                orden.KilometrajeIngreso = Convert.ToInt32(Kilometraje);
                orden.Diagnostico = txtDiagnostico.Text.Trim();
                orden.Autorizada = chkAutorizada.Checked;
                negocio.GuardarOrden(orden);
                MessageBox.Show("Orden guardada correctamente.");
                Limpiar();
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

        //Metodo para cargar la orden seleccionada para consultar sus datos.
        public void CargarOrden(int id)
        {
            OrdenServicio orden = negocio.ObtenerOrden(id);
            idSeleccionado = orden.Id;
            ClienteId = orden.ClienteId;
            VehiculoId = orden.VehiculoId;
            MecanicoId = orden.MecanicoId;
            Fecha = orden.Fecha;
            FechaEstimadaEntrega = orden.FechaEstimadaEntrega;
            Kilometraje = orden.KilometrajeIngreso.ToString();
            totalRefacciones = orden.TotalRefacciones;
            Descripcion = orden.Descripcion;
            txtDiagnostico.Text = orden.Diagnostico;
            chkAutorizada.Checked = orden.Autorizada;
            lblOrdenActual.Text = "Orden #" + orden.Id + " · " + orden.Estado;
            detalles.Clear();
            foreach (DetalleOrdenServicio detalle in orden.Servicios)
            {
                DetalleOrdenServicio copia = new DetalleOrdenServicio(detalle.ServicioId, detalle.Nombre, detalle.Cantidad, detalle.Precio);
                copia.Descuento = detalle.Descuento;
                copia.Observaciones = detalle.Observaciones;
                detalles.Add(copia);
            }

            MostrarDetalle();
            bool editable = negocio.OrdenCerrada(orden.Estado) == false;
            HabilitarCampos(editable);
            btnGuardar.Enabled = editable;
        }

        //Metodo para limpiar la orden capturada para comenzar otra captura.
        private void Limpiar()
        {
            idSeleccionado = 0;
            lblOrdenActual.Text = "Orden nueva";
            txtDiagnostico.Clear();
            chkAutorizada.Checked = false;
            HabilitarCampos(true);
            btnGuardar.Enabled = true;
            LimpiarCampos();
            detalles.Clear();
            totalRefacciones = 0;
            cmbServicio.SelectedIndex = -1;
            txtCantidad.Text = "1";
            errorProvider1.Clear();
            MostrarDetalle();
        }

        //Boton para limpiar la captura y quitar la selección actual.
        //Restablece la captura para comenzar otro registro; este botón no elimina filas de la base de
        //datos.
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            try
            {
                Limpiar();
                CargarDatos();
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

        private List<Vehiculo> vehiculos = new List<Vehiculo>();
        private int ClienteId
        {
            get
            {
                if (cmbCliente.SelectedIndex < 0)
                    return 0;
                Cliente cliente = (Cliente)cmbCliente.SelectedItem;
                return cliente.Id;
            }

            set
            {
                cmbCliente.SelectedIndex = -1;
                foreach (Cliente cliente in cmbCliente.Items)
                {
                    if (cliente.Id == value)
                    {
                        cmbCliente.SelectedItem = cliente;
                        return;
                    }
                }
            }
        }

        private int VehiculoId
        {
            get
            {
                if (cmbVehiculo.SelectedIndex < 0)
                    return 0;
                Vehiculo vehiculo = (Vehiculo)cmbVehiculo.SelectedItem;
                return vehiculo.Id;
            }

            set
            {
                cmbVehiculo.SelectedIndex = -1;
                foreach (Vehiculo vehiculo in cmbVehiculo.Items)
                {
                    if (vehiculo.Id == value)
                    {
                        cmbVehiculo.SelectedItem = vehiculo;
                        return;
                    }
                }
            }
        }

        private int MecanicoId
        {
            get
            {
                if (cmbMecanico.SelectedIndex < 0)
                    return 0;
                Mecanico mecanico = (Mecanico)cmbMecanico.SelectedItem;
                return mecanico.Id;
            }

            set
            {
                cmbMecanico.SelectedIndex = -1;
                foreach (Mecanico mecanico in cmbMecanico.Items)
                {
                    if (mecanico.Id == value)
                    {
                        cmbMecanico.SelectedItem = mecanico;
                        return;
                    }
                }
            }
        }

        private DateTime Fecha
        {
            get
            {
                return dtpFecha.Value.Date;
            }

            set
            {
                dtpFecha.Value = value.Date;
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

        //Metodo para cargar los clientes, vehículos y mecánicos en los controles de la orden.
        private void CargarDatos(List<Cliente> clientes, List<Vehiculo> listaVehiculos, List<Mecanico> mecanicos)
        {
            vehiculos = listaVehiculos;
            cmbCliente.Items.Clear();
            cmbVehiculo.Items.Clear();
            cmbMecanico.Items.Clear();
            foreach (Cliente cliente in clientes)
                cmbCliente.Items.Add(cliente);
            foreach (Mecanico mecanico in mecanicos)
                cmbMecanico.Items.Add(mecanico);
            Limpiar();
        }

        //Evento para cargar el kilometraje del vehículo seleccionado.
        private void cmbVehiculo_SelectedIndexChanged(object sender, EventArgs e)
        {
            Kilometraje = "0";
            if (cmbVehiculo.SelectedIndex >= 0)
            {
                Vehiculo vehiculo = (Vehiculo)cmbVehiculo.SelectedItem;
                Kilometraje = vehiculo.Kilometraje.ToString();
            }
        }

        //Evento para mostrar solamente los vehículos del cliente seleccionado.
        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbVehiculo.Items.Clear();
            foreach (Vehiculo vehiculo in vehiculos)
            {
                if (vehiculo.ClienteId == ClienteId)
                    cmbVehiculo.Items.Add(vehiculo);
            }
        }

        private DateTime FechaEstimadaEntrega
        {
            get
            {
                return dtpFechaEstimadaEntrega.Value.Date;
            }

            set
            {
                dtpFechaEstimadaEntrega.Value = value;
            }
        }

        private string Kilometraje
        {
            get
            {
                return txtKilometraje.Text;
            }

            set
            {
                txtKilometraje.Text = value;
            }
        }

        //Metodo para validar la captura y muestra los errores junto a los campos.
        private bool ValidarCampos()
        {
            bool correcto = true;
            errorProvider1.Clear();
            if (FechaEstimadaEntrega < Fecha)
            {
                errorProvider1.SetError(dtpFechaEstimadaEntrega, "La entrega no puede ser anterior al ingreso.");
                correcto = false;
            }

            try
            {
                int kilometraje = Convert.ToInt32(txtKilometraje.Text);
                if (kilometraje < 0)
                    throw new ArgumentException();
            }
            catch (Exception)
            {
                errorProvider1.SetError(txtKilometraje, "Escribe un kilometraje entero mayor o igual que cero.");
                correcto = false;
            }

            if (ClienteId == 0)
            {
                errorProvider1.SetError(cmbCliente, "Selecciona un cliente.");
                correcto = false;
            }

            if (VehiculoId == 0)
            {
                errorProvider1.SetError(cmbVehiculo, "Selecciona un vehículo del cliente.");
                correcto = false;
            }

            if (MecanicoId == 0)
            {
                errorProvider1.SetError(cmbMecanico, "Selecciona un mecánico.");
                correcto = false;
            }

            if (Fecha > DateTime.Today)
            {
                errorProvider1.SetError(dtpFecha, "La fecha no puede ser futura.");
                correcto = false;
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                errorProvider1.SetError(txtDescripcion, "Escribe el motivo de ingreso.");
                correcto = false;
            }

            return correcto;
        }

        //Metodo para limpiar los campos y restablece los valores de la captura.
        private void LimpiarCampos()
        {
            cmbCliente.SelectedIndex = -1;
            cmbVehiculo.Items.Clear();
            cmbMecanico.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Today;
            txtDescripcion.Clear();
            dtpFechaEstimadaEntrega.Value = DateTime.Today;
            txtKilometraje.Text = "0";
            errorProvider1.Clear();
        }

        //Metodo para habilitar o deshabilita la edición de los datos de la orden.
        private void HabilitarCampos(bool habilitado)
        {
            txtDiagnostico.Enabled = habilitado;
            chkAutorizada.Enabled = habilitado;
            txtKilometraje.Enabled = habilitado;
            dtpFechaEstimadaEntrega.Enabled = habilitado;
            cmbCliente.Enabled = habilitado;
            cmbVehiculo.Enabled = habilitado;
            cmbMecanico.Enabled = habilitado;
            dtpFecha.Enabled = habilitado;
            txtDescripcion.Enabled = habilitado;
            cmbServicio.Enabled = habilitado;
            txtCantidad.Enabled = habilitado;
            btnAgregarServicio.Enabled = habilitado;
            btnQuitarServicio.Enabled = habilitado;
        }
    }
}
