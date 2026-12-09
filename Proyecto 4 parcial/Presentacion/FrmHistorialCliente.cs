using Proyecto_4_parcial.Modelos;
using Proyecto_4_parcial.Negocio;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class FrmHistorialCliente : Form
    {
        private TallerServicio negocio = new TallerServicio();
        //Constructor del formulario que inicializa los controles.
        //InitializeComponent crea los controles; aquí se completan las propiedades necesarias para utilizar
        //la ventana.
        public FrmHistorialCliente()
        {
            InitializeComponent();
            dgvVehiculos.Columns.Add("Id", "ID");
            dgvVehiculos.Columns.Add("Placa", "Placa");
            dgvVehiculos.Columns.Add("Marca", "Marca");
            dgvVehiculos.Columns.Add("Modelo", "Modelo");
            dgvVehiculos.Columns.Add("Tipo", "Tipo");
            dgvVehiculos.Columns.Add("Activo", "Activo");
            dgvOrdenes.Columns.Add("Id", "Orden");
            dgvOrdenes.Columns.Add("Vehiculo", "Vehículo");
            dgvOrdenes.Columns.Add("Fecha", "Ingreso");
            dgvOrdenes.Columns.Add("Estado", "Estado");
            dgvOrdenes.Columns.Add("Total", "Total");
            dgvVehiculos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        }

        //Constructor del formulario que recibe el servicio de negocio.
        //Recibe la misma instancia de negocio para conservar el usuario y sus permisos al trabajar en este
        //formulario.
        public FrmHistorialCliente(TallerServicio servicio, int clienteId) : this()
        {
            negocio = servicio;
            lblCliente.Text = "Cliente: " + negocio.ObtenerCliente(clienteId).ToString();
            foreach (Vehiculo vehiculo in negocio.HistorialVehiculosCliente(clienteId))
                dgvVehiculos.Rows.Add(vehiculo.Id, vehiculo.Placa, vehiculo.Marca, vehiculo.Modelo, vehiculo.Tipo, vehiculo.Activo);
            foreach (OrdenServicio orden in negocio.HistorialOrdenesCliente(clienteId))
                dgvOrdenes.Rows.Add(orden.Id, orden.DatosVehiculo, orden.Fecha, orden.Estado, orden.Total);
        }

        //Boton para abrir el detalle de la orden seleccionada.
        private void btnVerOrden_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvOrdenes.CurrentRow == null)
                    throw new ArgumentException("Selecciona una orden.");
                int id = Convert.ToInt32(dgvOrdenes.CurrentRow.Cells[0].Value);
                using (FrmConsultaOrdenes formulario = new FrmConsultaOrdenes(negocio))
                {
                    formulario.CargarOrden(id);
                    formulario.StartPosition = FormStartPosition.CenterParent;
                    formulario.ShowDialog(this);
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

        //Boton para cerrar el formulario.
        //Cierra esta ventana y permite continuar utilizando el formulario principal.
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
