namespace Proyecto_4_parcial.Presentacion
{
    partial class FrmHistorialCliente
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTituloVista;
        private Label lblPaso1;
        private Label lblPaso2;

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
            lblTituloVista = new Label();
            lblTituloVista.Name = "lblTituloVista";
            lblTituloVista.Text = "1.1 Historial del cliente";
            lblTituloVista.Location = new Point(20, 12);
            lblTituloVista.Size = new Size(1060, 32);
            lblTituloVista.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTituloVista.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblTituloVista);
            lblPaso1 = new Label();
            lblPaso1.Name = "lblPaso1";
            lblPaso1.Text = "1. Consulta los vehículos registrados del cliente";
            lblPaso1.Location = new Point(20, 79);
            lblPaso1.Size = new Size(1060, 25);
            lblPaso1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblPaso1);
            lblPaso2 = new Label();
            lblPaso2.Name = "lblPaso2";
            lblPaso2.Text = "2. Selecciona una orden para consultar su detalle";
            lblPaso2.Location = new Point(20, 320);
            lblPaso2.Size = new Size(1060, 25);
            lblPaso2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblPaso2);
            lblCliente.Name = "lblCliente";
            lblCliente.Location = new Point(20, 48);
            lblCliente.Size = new Size(1000, 30);
            lblCliente.Text = "Cliente:";
            Controls.Add(lblCliente);
            lblVehiculos.Name = "lblVehiculos";
            lblVehiculos.Location = new Point(20, 105);
            lblVehiculos.Size = new Size(700, 30);
            lblVehiculos.Text = "Vehículos registrados (incluye bajas):";
            Controls.Add(lblVehiculos);
            dgvVehiculos.Name = "dgvVehiculos";
            dgvVehiculos.Location = new Point(20, 135);
            dgvVehiculos.Size = new Size(1060, 170);
            dgvVehiculos.ReadOnly = true;
            dgvVehiculos.AllowUserToAddRows = false;
            dgvVehiculos.AllowUserToDeleteRows = false;
            dgvVehiculos.MultiSelect = false;
            dgvVehiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVehiculos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(dgvVehiculos);
            lblOrdenes.Name = "lblOrdenes";
            lblOrdenes.Location = new Point(20, 350);
            lblOrdenes.Size = new Size(700, 30);
            lblOrdenes.Text = "Órdenes de sus vehículos:";
            Controls.Add(lblOrdenes);
            dgvOrdenes.Name = "dgvOrdenes";
            dgvOrdenes.Location = new Point(20, 380);
            dgvOrdenes.Size = new Size(1060, 245);
            dgvOrdenes.ReadOnly = true;
            dgvOrdenes.AllowUserToAddRows = false;
            dgvOrdenes.AllowUserToDeleteRows = false;
            dgvOrdenes.MultiSelect = false;
            dgvOrdenes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrdenes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrdenes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(dgvOrdenes);
            btnCerrar.TabIndex = 0;
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Location = new Point(20, 640);
            btnCerrar.Size = new Size(100, 30);
            btnCerrar.Text = "Cerrar";
            btnCerrar.Click += btnCerrar_Click;
            Controls.Add(btnCerrar);
            btnVerOrden.TabIndex = 1;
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
            Text = "1.1 Historial del cliente";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
