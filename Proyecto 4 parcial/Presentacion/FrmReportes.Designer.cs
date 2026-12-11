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
            lblReporte = new Label();
            cmbReporte = new ComboBox();
            lblId = new Label();
            txtId = new TextBox();
            btnVerOrden = new Button();
            btnCerrar = new Button();
            dgvDatos = new DataGridView();
            lblTituloVista = new Label();
            lblPaso1 = new Label();
            lblPaso2 = new Label();
            lblPaso3 = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // lblReporte
            // 
            lblReporte.Location = new Point(20, 100);
            lblReporte.Name = "lblReporte";
            lblReporte.Size = new Size(90, 24);
            lblReporte.TabIndex = 4;
            lblReporte.Text = "Reporte:";
            // 
            // cmbReporte
            // 
            cmbReporte.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReporte.Location = new Point(20, 127);
            cmbReporte.Name = "cmbReporte";
            cmbReporte.Size = new Size(330, 31);
            cmbReporte.TabIndex = 0;
            cmbReporte.SelectedIndexChanged += cmbReporte_SelectedIndexChanged;
            // 
            // lblId
            // 
            lblId.Location = new Point(20, 180);
            lblId.Name = "lblId";
            lblId.Size = new Size(233, 25);
            lblId.TabIndex = 5;
            lblId.Text = "Buscar en el historial:";
            // 
            // txtId
            // 
            txtId.Location = new Point(20, 210);
            txtId.MaxLength = 200;
            txtId.Name = "txtId";
            txtId.Size = new Size(330, 30);
            txtId.TabIndex = 1;
            txtId.TextChanged += txtId_TextChanged;
            // 
            // btnVerOrden
            // 
            btnVerOrden.Location = new Point(20, 390);
            btnVerOrden.Name = "btnVerOrden";
            btnVerOrden.Size = new Size(330, 34);
            btnVerOrden.TabIndex = 4;
            btnVerOrden.Text = "Ver detalle de orden";
            btnVerOrden.Visible = false;
            btnVerOrden.Click += btnVerOrden_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(20, 265);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(155, 34);
            btnCerrar.TabIndex = 3;
            btnCerrar.Text = "Cerrar";
            btnCerrar.Click += btnCerrar_Click;
            // 
            // dgvDatos
            // 
            dgvDatos.AllowUserToAddRows = false;
            dgvDatos.AllowUserToDeleteRows = false;
            dgvDatos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgvDatos.ColumnHeadersHeight = 29;
            dgvDatos.Location = new Point(370, 105);
            dgvDatos.MultiSelect = false;
            dgvDatos.Name = "dgvDatos";
            dgvDatos.ReadOnly = true;
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatos.Size = new Size(710, 555);
            dgvDatos.TabIndex = 6;
            // 
            // lblTituloVista
            // 
            lblTituloVista.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTituloVista.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTituloVista.Location = new Point(20, 12);
            lblTituloVista.Name = "lblTituloVista";
            lblTituloVista.Size = new Size(1060, 32);
            lblTituloVista.TabIndex = 0;
            lblTituloVista.Text = "7. Consultas y reportes";
            // 
            // lblPaso1
            // 
            lblPaso1.AutoSize = true;
            lblPaso1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso1.Location = new Point(20, 60);
            lblPaso1.Name = "lblPaso1";
            lblPaso1.Size = new Size(197, 23);
            lblPaso1.TabIndex = 1;
            lblPaso1.Text = "1. Selecciona el reporte";
            // 
            // lblPaso2
            // 
            lblPaso2.AutoSize = true;
            lblPaso2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso2.Location = new Point(370, 60);
            lblPaso2.Name = "lblPaso2";
            lblPaso2.Size = new Size(194, 23);
            lblPaso2.TabIndex = 2;
            lblPaso2.Text = "2. Revisa los resultados";
            // 
            // lblPaso3
            // 
            lblPaso3.AutoSize = true;
            lblPaso3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso3.Location = new Point(20, 330);
            lblPaso3.Name = "lblPaso3";
            lblPaso3.Size = new Size(274, 23);
            lblPaso3.TabIndex = 3;
            lblPaso3.Text = "3. Consulta el detalle de la orden";
            lblPaso3.Visible = false;
            // 
            // FrmReportes
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1100, 700);
            Controls.Add(lblTituloVista);
            Controls.Add(lblPaso1);
            Controls.Add(lblPaso2);
            Controls.Add(lblPaso3);
            Controls.Add(lblReporte);
            Controls.Add(cmbReporte);
            Controls.Add(lblId);
            Controls.Add(txtId);
            Controls.Add(btnCerrar);
            Controls.Add(dgvDatos);
            Controls.Add(btnVerOrden);
            Font = new Font("Segoe UI", 10F);
            Name = "FrmReportes";
            Text = "7. Consultas y reportes";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
