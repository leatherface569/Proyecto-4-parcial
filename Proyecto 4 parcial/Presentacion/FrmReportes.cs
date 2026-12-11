using Proyecto_4_parcial.Modelos;
using Proyecto_4_parcial.Negocio;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class FrmReportes : Form
    {
        private TallerServicio negocio = new TallerServicio();
        private string reporteConsultado = "";
        private List<OrdenServicio> historial = new List<OrdenServicio>();
        //Constructor del formulario que inicializa los controles.
        //InitializeComponent crea los controles; aquí se completan las propiedades necesarias para utilizar
        //la ventana.
        public FrmReportes()
        {
            InitializeComponent();
            new LimiteTexto(txtId);

            dgvDatos.Columns.Add("Id", "ID");
            dgvDatos.Columns.Add("Nombre", "Nombre");
            dgvDatos.Columns.Add("Detalle", "Detalle");
            dgvDatos.Columns.Add("Cantidad", "Cantidad");
            dgvDatos.Columns.Add("Importe", "Importe");
            dgvDatos.Columns.Add("Saldo", "Saldos pendientes");
            dgvDatos.Columns.Add("Estado", "Estado");
            dgvDatos.Columns.Add("Fecha", "Fecha");
            dgvDatos.Columns["Id"].FillWeight = 45;
            dgvDatos.Columns["Nombre"].FillWeight = 200;
            dgvDatos.Columns["Detalle"].FillWeight = 180;
            dgvDatos.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvDatos.Columns["Fecha"].MinimumWidth = 110;
        }

        //Constructor del formulario que recibe el servicio de negocio.
        //Recibe la misma instancia de negocio para conservar el usuario y sus permisos al trabajar en este
        //formulario.
        public FrmReportes(TallerServicio servicio) : this()
        {
            negocio = servicio;
            if (negocio.UsuarioActual.Perfil == "Almacen")
                cmbReporte.Items.Add("Stock bajo");
            else
            {
                cmbReporte.Items.Add("Historial por vehículo");
                cmbReporte.Items.Add("Órdenes activas");
                cmbReporte.Items.Add("Stock bajo");
                cmbReporte.Items.Add("Servicios frecuentes");
                cmbReporte.Items.Add("Productividad de mecánicos");
                cmbReporte.Items.Add("Clientes con mayor facturación");
                cmbReporte.Items.Add("Saldos pendientes");
            }

            cmbReporte.SelectedIndex = 0;
        }

        //Evento para mostrar el reporte al elegirlo y habilitar solo sus opciones.
        private void cmbReporte_SelectedIndexChanged(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            dgvDatos.Rows.Clear();
            reporteConsultado = "";
            lblPaso3.Visible = cmbReporte.Text == "Órdenes activas";
            btnVerOrden.Visible = cmbReporte.Text == "Órdenes activas";
            lblId.Visible = cmbReporte.Text == "Historial por vehículo";
            txtId.Visible = cmbReporte.Text == "Historial por vehículo";

            if (cmbReporte.SelectedIndex < 0)
                return;

            if (cmbReporte.Text == "Historial por vehículo")
            {
                try
                {
                    historial = negocio.ObtenerOrdenes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.GetBaseException().Message);
                    return;
                }
            }

            ConsultarReporte();
        }

        //Evento para filtrar el historial por cualquier dato mientras se escribe.
        private void txtId_TextChanged(object sender, EventArgs e)
        {
            if (cmbReporte.Text == "Historial por vehículo")
                ConsultarReporte();
        }

        //Metodo para consultar el reporte seleccionado y mostrar sus resultados.
        //Solicita el reporte elegido y coloca sus filas en la tabla; ajusta las columnas según el tipo de
        //resultado.
        private void ConsultarReporte()
        {
            errorProvider1.Clear();
            if (cmbReporte.SelectedIndex < 0)
                errorProvider1.SetError(cmbReporte, "Selecciona un reporte.");
            if (errorProvider1.HasErrors)
                return;
            try
            {
                dgvDatos.Rows.Clear();
                reporteConsultado = "";
                if (cmbReporte.Text == "Historial por vehículo")
                {
                    string busqueda = txtId.Text.Trim().ToLower();
                    foreach (OrdenServicio orden in historial)
                    {
                        string datos = orden.Id + " " + orden.VehiculoId + " " + orden.NombreCliente + " " + orden.DatosVehiculo + " " + orden.NombreMecanico + " " + orden.Descripcion + " " + orden.Estado + " " + orden.Fecha.ToString("dd/MM/yyyy") + " " + orden.Total;
                        if (datos.ToLower().Contains(busqueda))
                            dgvDatos.Rows.Add(orden.Id, orden.NombreCliente, orden.DatosVehiculo, 1, orden.Total, 0, orden.Estado, orden.Fecha);
                    }
                }
                else
                {
                    foreach (FilaReporte fila in negocio.ConsultarReporte(cmbReporte.Text, 0))
                        dgvDatos.Rows.Add(fila.Id, fila.Nombre, fila.Detalle, fila.Cantidad, fila.Importe, fila.Saldo, fila.Estado, fila.Fecha);
                }
                reporteConsultado = cmbReporte.Text;
                dgvDatos.Columns[4].HeaderText = "Importe";
                dgvDatos.Columns[5].HeaderText = "Saldos pendientes";
                dgvDatos.Columns[5].DefaultCellStyle.Format = "C2";
                dgvDatos.Columns[5].MinimumWidth = 160;
                dgvDatos.Columns[4].DefaultCellStyle.Format = "C2";
                if (cmbReporte.Text == "Productividad de mecánicos")
                {
                    dgvDatos.Columns[4].HeaderText = "Horas";
                    dgvDatos.Columns[4].DefaultCellStyle.Format = "N2";
                    dgvDatos.Columns[5].HeaderText = "Importe asociado";
                }

                dgvDatos.Columns[5].Visible = cmbReporte.Text == "Saldos pendientes" || cmbReporte.Text == "Productividad de mecánicos";
                dgvDatos.Columns[4].Visible = cmbReporte.Text != "Stock bajo";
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

        //Boton para abrir el detalle de la orden seleccionada.
        private void btnVerOrden_Click(object sender, EventArgs e)
        {
            try
            {
                if (reporteConsultado != "Órdenes activas")
                    throw new ArgumentException("Selecciona Órdenes activas para ver el detalle.");
                if (dgvDatos.CurrentRow == null)
                    throw new ArgumentException("Selecciona una orden.");
                int id = Convert.ToInt32(dgvDatos.CurrentRow.Cells[0].Value);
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
