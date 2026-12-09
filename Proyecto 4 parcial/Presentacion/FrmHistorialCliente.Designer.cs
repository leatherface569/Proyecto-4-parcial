namespace Proyecto_4_parcial.Presentacion
{
    partial class FrmHistorialCliente
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblCliente;
        private Label lblVehiculos;
        private DataGridView dgvVehiculos;
        private Label lblOrdenes;
        private DataGridView dgvOrdenes;
        private Button btnVerOrden;
        private Button btnCerrar;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblCliente = new Label();
            lblVehiculos = new Label();
            dgvVehiculos = new DataGridView();
            lblOrdenes = new Label();
            dgvOrdenes = new DataGridView();
            btnVerOrden = new Button();
            btnCerrar = new Button();
            SuspendLayout();
            lblCliente.Name = "lblCliente";
            lblCliente.Location = new Point(20, 15);
            lblCliente.Size = new Size(1000, 30);
            lblCliente.Text = "Cliente:";
            Controls.Add(lblCliente);
            lblVehiculos.Name = "lblVehiculos";
            lblVehiculos.Location = new Point(20, 50);
            lblVehiculos.Size = new Size(700, 30);
            lblVehiculos.Text = "Vehículos registrados (incluye bajas):";
            Controls.Add(lblVehiculos);
            dgvVehiculos.Name = "dgvVehiculos";
            dgvVehiculos.Location = new Point(20, 80);
            dgvVehiculos.Size = new Size(1060, 220);
            dgvVehiculos.ReadOnly = true;
            dgvVehiculos.AllowUserToAddRows = false;
            dgvVehiculos.AllowUserToDeleteRows = false;
            dgvVehiculos.MultiSelect = false;
            dgvVehiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVehiculos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(dgvVehiculos);
            lblOrdenes.Name = "lblOrdenes";
            lblOrdenes.Location = new Point(20, 325);
            lblOrdenes.Size = new Size(700, 30);
            lblOrdenes.Text = "Órdenes de sus vehículos:";
            Controls.Add(lblOrdenes);
            dgvOrdenes.Name = "dgvOrdenes";
            dgvOrdenes.Location = new Point(20, 355);
            dgvOrdenes.Size = new Size(1060, 270);
            dgvOrdenes.ReadOnly = true;
            dgvOrdenes.AllowUserToAddRows = false;
            dgvOrdenes.AllowUserToDeleteRows = false;
            dgvOrdenes.MultiSelect = false;
            dgvOrdenes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrdenes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrdenes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(dgvOrdenes);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Location = new Point(20, 640);
            btnCerrar.Size = new Size(100, 30);
            btnCerrar.Text = "Cerrar";
            btnCerrar.Click += btnCerrar_Click;
            Controls.Add(btnCerrar);
            btnVerOrden.Name = "btnVerOrden";
            btnVerOrden.Text = "Ver detalle de orden";
            btnVerOrden.Location = new Point(140, 640);
            btnVerOrden.Size = new Size(210, 32);
            btnVerOrden.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVerOrden.Click += btnVerOrden_Click;
            Controls.Add(btnVerOrden);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(1100, 700);
            Name = "FrmHistorialCliente";
            Text = "Historial del cliente";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
