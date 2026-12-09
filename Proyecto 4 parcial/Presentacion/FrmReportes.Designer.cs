namespace Proyecto_4_parcial.Presentacion
{
    partial class FrmReportes
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTituloVista;
        private Label lblPaso1;
        private Label lblPaso2;
        private Label lblPaso3;

        private ErrorProvider errorProvider1;
        private Label lblReporte;
        private ComboBox cmbReporte;
        private Label lblId;
        private TextBox txtId;
        private Button btnConsultar;
        private Button btnVerOrden;
        private Button btnCerrar;
        private DataGridView dgvDatos;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            errorProvider1 = new ErrorProvider(components);
            errorProvider1.ContainerControl = this;
            lblReporte = new Label();
            cmbReporte = new ComboBox();
            lblId = new Label();
            txtId = new TextBox();
            btnConsultar = new Button();
            btnVerOrden = new Button();
            btnCerrar = new Button();
            dgvDatos = new DataGridView();
            SuspendLayout();
            lblTituloVista = new Label();
            lblTituloVista.Name = "lblTituloVista";
            lblTituloVista.Text = "7. Consultas y reportes";
            lblTituloVista.Location = new Point(20, 12);
            lblTituloVista.Size = new Size(1060, 32);
            lblTituloVista.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTituloVista.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblTituloVista);
            lblPaso1 = new Label();
            lblPaso1.Name = "lblPaso1";
            lblPaso1.Text = "1. Selecciona el reporte y pulsa Consultar";
            lblPaso1.Location = new Point(20, 49);
            lblPaso1.Size = new Size(1060, 25);
            lblPaso1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblPaso1);
            lblPaso2 = new Label();
            lblPaso2.Name = "lblPaso2";
            lblPaso2.Text = "2. Revisa los resultados de la consulta";
            lblPaso2.Location = new Point(20, 129);
            lblPaso2.Size = new Size(1060, 25);
            lblPaso2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblPaso2);
            lblPaso3 = new Label();
            lblPaso3.Name = "lblPaso3";
            lblPaso3.Text = "3. Abre el detalle si el resultado corresponde a una orden";
            lblPaso3.Location = new Point(20, 614);
            lblPaso3.Size = new Size(1060, 25);
            lblPaso3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblPaso3);
            lblReporte.Name = "lblReporte";
            lblReporte.Location = new Point(20, 85);
            lblReporte.Size = new Size(90, 30);
            lblReporte.Text = "Reporte:";
            Controls.Add(lblReporte);
            cmbReporte.TabIndex = 2;
            cmbReporte.Name = "cmbReporte";
            cmbReporte.Location = new Point(110, 82);
            cmbReporte.Size = new Size(330, 30);
            cmbReporte.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(cmbReporte);
            lblId.Name = "lblId";
            lblId.Location = new Point(455, 85);
            lblId.Size = new Size(225, 30);
            lblId.Text = "ID vehículo (solo historial):";
            Controls.Add(lblId);
            txtId.TabIndex = 3;
            txtId.Name = "txtId";
            txtId.Location = new Point(690, 82);
            txtId.Size = new Size(90, 30);
            Controls.Add(txtId);
            btnConsultar.TabIndex = 0;
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Location = new Point(800, 80);
            btnConsultar.Size = new Size(115, 30);
            btnConsultar.Text = "Consultar";
            btnConsultar.Click += btnConsultar_Click;
            Controls.Add(btnConsultar);
            btnCerrar.TabIndex = 1;
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Location = new Point(930, 80);
            btnCerrar.Size = new Size(100, 30);
            btnCerrar.Text = "Cerrar";
            btnCerrar.Click += btnCerrar_Click;
            Controls.Add(btnCerrar);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.Location = new Point(20, 165);
            dgvDatos.Size = new Size(1060, 435);
            dgvDatos.ReadOnly = true;
            dgvDatos.AllowUserToAddRows = false;
            dgvDatos.AllowUserToDeleteRows = false;
            dgvDatos.MultiSelect = false;
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDatos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(dgvDatos);
            btnVerOrden.TabIndex = 4;
            btnVerOrden.Name = "btnVerOrden";
            btnVerOrden.Text = "Ver detalle de orden";
            btnVerOrden.Location = new Point(20, 650);
            btnVerOrden.Size = new Size(210, 32);
            btnVerOrden.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVerOrden.Click += btnVerOrden_Click;
            Controls.Add(btnVerOrden);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(1100, 700);
            Name = "FrmReportes";
            Text = "7. Consultas y reportes";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
