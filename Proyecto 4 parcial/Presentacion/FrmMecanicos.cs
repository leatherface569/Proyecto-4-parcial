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

        public FrmMecanicos()
        {
            InitializeComponent();
            dgvDatos.Columns.Add("Id", "Id");
            dgvDatos.Columns.Add("Nombre", "Nombre");
            dgvDatos.Columns.Add("Telefono", "Telefono");
            dgvDatos.Columns.Add("Especialidad", "Especialidad");
        }
        public FrmMecanicos(TallerServicio servicio) : this()
        {
            negocio = servicio;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ucMecanico1.ValidarCampos()) return;
            try
            {
                Mecanico registro = new Mecanico(idSeleccionado, ucMecanico1.Nombre.Trim(), ucMecanico1.Telefono.Trim(), ucMecanico1.Especialidad.Trim());
                negocio.GuardarMecanico(registro);
                MessageBox.Show("Registro guardado correctamente.");
                idSeleccionado = 0;
                ucMecanico1.Limpiar();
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
            foreach (Mecanico registro in negocio.ObtenerMecanicos())
            {
                dgvDatos.Rows.Add(registro.Id, registro.Nombre, registro.Telefono, registro.Especialidad);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvDatos.Rows.Clear();
            try
            {
                int id = Convert.ToInt32(txtBuscar.Text);
                Mecanico registro = negocio.ObtenerMecanico(id);
                dgvDatos.Rows.Add(registro.Id, registro.Nombre, registro.Telefono, registro.Especialidad);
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
                Mecanico registro = negocio.ObtenerMecanico(idSeleccionado);
                ucMecanico1.Nombre = registro.Nombre;
                ucMecanico1.Telefono = registro.Telefono;
                ucMecanico1.Especialidad = registro.Especialidad;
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
                negocio.ObtenerMecanico(idSeleccionado);
                DialogResult respuesta = MessageBox.Show("¿Dar de baja el registro?", "Confirmar", MessageBoxButtons.YesNo);
                if (respuesta == DialogResult.Yes)
                {
                    negocio.EliminarMecanico(idSeleccionado);
                    idSeleccionado = 0;
                    ucMecanico1.Limpiar();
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
            ucMecanico1.Limpiar();
        }
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
