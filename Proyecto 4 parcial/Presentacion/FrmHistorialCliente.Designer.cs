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
            lblPaso1.AutoSize = true;
            lblPaso1.Name = "lblPaso1";
            lblPaso1.Text = "1. Vehículos del cliente";
            lblPaso1.Location = new Point(20, 110);
            lblPaso1.Size = new Size(440, 28);
            lblPaso1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso1.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            Controls.Add(lblPaso1);
            lblPaso2 = new Label();
            lblPaso2.AutoSize = true;
            lblPaso2.Name = "lblPaso2";
            lblPaso2.Text = "2. Órdenes e historial del cliente";
            lblPaso2.Location = new Point(490, 110);
            lblPaso2.Size = new Size(590, 28);
            lblPaso2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso2.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            Controls.Add(lblPaso2);
            lblCliente.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblCliente.Name = "lblCliente";
            lblCliente.Location = new Point(20, 58);
            lblCliente.Size = new Size(1060, 35);
            lblCliente.Text = "Cliente:";
            Controls.Add(lblCliente);
            lblVehiculos.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblVehiculos.Name = "lblVehiculos";
            lblVehiculos.Location = new Point(20, 143);
            lblVehiculos.Size = new Size(440, 25);
            lblVehiculos.Text = "Vehículos registrados (incluye bajas):";
            Controls.Add(lblVehiculos);
            dgvVehiculos.Name = "dgvVehiculos";
            dgvVehiculos.Location = new Point(20, 175);
            dgvVehiculos.Size = new Size(440, 430);
            dgvVehiculos.ReadOnly = true;
            dgvVehiculos.AllowUserToAddRows = false;
            dgvVehiculos.AllowUserToDeleteRows = false;
            dgvVehiculos.MultiSelect = false;
            dgvVehiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgvVehiculos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(dgvVehiculos);
            lblOrdenes.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblOrdenes.Name = "lblOrdenes";
            lblOrdenes.Location = new Point(490, 143);
            lblOrdenes.Size = new Size(590, 25);
            lblOrdenes.Text = "Órdenes de sus vehículos:";
            Controls.Add(lblOrdenes);
            dgvOrdenes.Name = "dgvOrdenes";
            dgvOrdenes.Location = new Point(490, 175);
            dgvOrdenes.Size = new Size(590, 430);
            dgvOrdenes.ReadOnly = true;
            dgvOrdenes.AllowUserToAddRows = false;
            dgvOrdenes.AllowUserToDeleteRows = false;
            dgvOrdenes.MultiSelect = false;
            dgvOrdenes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrdenes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgvOrdenes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(dgvOrdenes);
            btnCerrar.TabIndex = 0;
            btnCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Location = new Point(20, 630);
            btnCerrar.Size = new Size(155, 34);
            btnCerrar.Text = "Cerrar";
            btnCerrar.Click += btnCerrar_Click;
            Controls.Add(btnCerrar);
            btnVerOrden.TabIndex = 1;
            btnVerOrden.Name = "btnVerOrden";
            btnVerOrden.Text = "Ver detalle de orden";
            btnVerOrden.Location = new Point(490, 630);
            btnVerOrden.Size = new Size(230, 34);
            btnVerOrden.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnVerOrden.Click += btnVerOrden_Click;
            Controls.Add(btnVerOrden);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(1100, 700);
            Name = "FrmHistorialCliente";
            Text = "1.1 Historial del cliente";
            AutoScroll = true;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
