using System.ComponentModel;
using Proyecto_4_parcial.Modelos;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class ucOrden : UserControl
    {
        private List<Vehiculo> vehiculos = new List<Vehiculo>();
        public ucOrden() { InitializeComponent(); }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int ClienteId
        {
            get
            {
                if (cmbCliente.SelectedIndex < 0) return 0;
                Cliente cliente = (Cliente)cmbCliente.SelectedItem;
                return cliente.Id;
            }
            set
            {
                cmbCliente.SelectedIndex = -1;
                foreach (Cliente cliente in cmbCliente.Items)
                {
                    if (cliente.Id == value) { cmbCliente.SelectedItem = cliente; return; }
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int VehiculoId
        {
            get
            {
                if (cmbVehiculo.SelectedIndex < 0) return 0;
                Vehiculo vehiculo = (Vehiculo)cmbVehiculo.SelectedItem;
                return vehiculo.Id;
            }
            set
            {
                cmbVehiculo.SelectedIndex = -1;
                foreach (Vehiculo vehiculo in cmbVehiculo.Items)
                {
                    if (vehiculo.Id == value) { cmbVehiculo.SelectedItem = vehiculo; return; }
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int MecanicoId
        {
            get
            {
                if (cmbMecanico.SelectedIndex < 0) return 0;
                Mecanico mecanico = (Mecanico)cmbMecanico.SelectedItem;
                return mecanico.Id;
            }
            set
            {
                cmbMecanico.SelectedIndex = -1;
                foreach (Mecanico mecanico in cmbMecanico.Items)
                {
                    if (mecanico.Id == value) { cmbMecanico.SelectedItem = mecanico; return; }
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime Fecha
        {
            get { return dtpFecha.Value.Date; }
            set { dtpFecha.Value = value.Date; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Descripcion
        {
            get { return txtDescripcion.Text; }
            set { txtDescripcion.Text = value; }
        }

        public void CargarDatos(List<Cliente> clientes, List<Vehiculo> listaVehiculos, List<Mecanico> mecanicos)
        {
            vehiculos = listaVehiculos;
            cmbCliente.Items.Clear();
            cmbVehiculo.Items.Clear();
            cmbMecanico.Items.Clear();
            foreach (Cliente cliente in clientes) cmbCliente.Items.Add(cliente);
            foreach (Mecanico mecanico in mecanicos) cmbMecanico.Items.Add(mecanico);
            Limpiar();
        }

        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbVehiculo.Items.Clear();
            foreach (Vehiculo vehiculo in vehiculos)
            {
                if (vehiculo.ClienteId == ClienteId) cmbVehiculo.Items.Add(vehiculo);
            }
        }

        public bool ValidarCampos()
        {
            bool correcto = true;
            errorProvider1.Clear();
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

        public void Limpiar()
        {
            cmbCliente.SelectedIndex = -1;
            cmbVehiculo.Items.Clear();
            cmbMecanico.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Today;
            txtDescripcion.Clear();
            errorProvider1.Clear();
        }
    }
}
