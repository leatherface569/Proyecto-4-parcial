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

        public FrmServicios()
        {
            InitializeComponent();
            dgvDatos.Columns.Add("Id", "Id");
            dgvDatos.Columns.Add("Nombre", "Nombre");
            dgvDatos.Columns.Add("Descripcion", "Descripcion");
            dgvDatos.Columns.Add("Precio", "Precio");
        }
        public FrmServicios(TallerServicio servicio) : this()
        {
            negocio = servicio;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ucServicio1.ValidarCampos()) return;
            try
            {
                Servicio registro = new Servicio(idSeleccionado, ucServicio1.Nombre.Trim(), ucServicio1.Descripcion.Trim(), Convert.ToDecimal(ucServicio1.Precio));
                negocio.GuardarServicio(registro);
                MessageBox.Show("Registro guardado correctamente.");
                idSeleccionado = 0;
                ucServicio1.Limpiar();
                dgvDatos.Rows.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            dgvDatos.Rows.Clear();
            foreach (Servicio registro in negocio.ObtenerServicios())
            {
                dgvDatos.Rows.Add(registro.Id, registro.Nombre, registro.Descripcion, registro.Precio);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvDatos.Rows.Clear();
            try
            {
                int id = Convert.ToInt32(txtBuscar.Text);
                Servicio registro = negocio.ObtenerServicio(id);
                dgvDatos.Rows.Add(registro.Id, registro.Nombre, registro.Descripcion, registro.Precio);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                idSeleccionado = Convert.ToInt32(dgvDatos.Rows[e.RowIndex].Cells[0].Value);
                Servicio registro = negocio.ObtenerServicio(idSeleccionado);
                ucServicio1.Nombre = registro.Nombre;
                ucServicio1.Descripcion = registro.Descripcion;
                ucServicio1.Precio = registro.Precio.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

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
                    ucServicio1.Limpiar();
                    dgvDatos.Rows.Clear();
                    MessageBox.Show("Registro dado de baja correctamente.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            idSeleccionado = 0;
            ucServicio1.Limpiar();
        }
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
