namespace Proyecto_4_parcial.Presentacion
{
    partial class FrmReportes
    {
        private System.ComponentModel.IContainer components = null;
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
            lblReporte.Name = "lblReporte";
            lblReporte.Location = new Point(20, 20);
            lblReporte.Size = new Size(90, 30);
            lblReporte.Text = "Reporte:";
            Controls.Add(lblReporte);
            cmbReporte.Name = "cmbReporte";
            cmbReporte.Location = new Point(110, 18);
            cmbReporte.Size = new Size(330, 30);
            cmbReporte.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(cmbReporte);
            lblId.Name = "lblId";
            lblId.Location = new Point(455, 20);
            lblId.Size = new Size(225, 30);
            lblId.Text = "ID vehículo (solo historial):";
            Controls.Add(lblId);
            txtId.Name = "txtId";
            txtId.Location = new Point(690, 18);
            txtId.Size = new Size(90, 30);
            Controls.Add(txtId);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Location = new Point(800, 16);
            btnConsultar.Size = new Size(115, 30);
            btnConsultar.Text = "Consultar";
            btnConsultar.Click += btnConsultar_Click;
            Controls.Add(btnConsultar);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Location = new Point(930, 16);
            btnCerrar.Size = new Size(100, 30);
            btnCerrar.Text = "Cerrar";
            btnCerrar.Click += btnCerrar_Click;
            Controls.Add(btnCerrar);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.Location = new Point(20, 70);
            dgvDatos.Size = new Size(1060, 560);
            dgvDatos.ReadOnly = true;
            dgvDatos.AllowUserToAddRows = false;
            dgvDatos.AllowUserToDeleteRows = false;
            dgvDatos.MultiSelect = false;
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDatos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(dgvDatos);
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
            Text = "Consultas y reportes";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
