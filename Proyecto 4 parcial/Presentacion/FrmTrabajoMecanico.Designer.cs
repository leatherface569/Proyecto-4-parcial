namespace Proyecto_4_parcial.Presentacion
{
    partial class FrmTrabajoMecanico
    {
        private System.ComponentModel.IContainer components = null;
        private ErrorProvider errorProvider1;
        private Label lblMecanico;
        private ComboBox cmbMecanico;
        private Button btnMostrar;
        private Button btnCerrar;
        private Label lblOrden;
        private Label lblDiagnostico;
        private TextBox txtDiagnostico;
        private Label lblHoras;
        private TextBox txtHoras;
        private Label lblActividad;
        private TextBox txtActividad;
        private Button btnGuardar;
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
            lblMecanico = new Label();
            cmbMecanico = new ComboBox();
            btnMostrar = new Button();
            btnCerrar = new Button();
            lblOrden = new Label();
            lblDiagnostico = new Label();
            txtDiagnostico = new TextBox();
            lblHoras = new Label();
            txtHoras = new TextBox();
            lblActividad = new Label();
            txtActividad = new TextBox();
            btnGuardar = new Button();
            dgvDatos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // lblMecanico
            // 
            lblMecanico.Location = new Point(20, 15);
            lblMecanico.Name = "lblMecanico";
            lblMecanico.Size = new Size(94, 30);
            lblMecanico.TabIndex = 0;
            lblMecanico.Text = "Mecánico:";
            // 
            // cmbMecanico
            // 
            cmbMecanico.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMecanico.Location = new Point(120, 13);
            cmbMecanico.Name = "cmbMecanico";
            cmbMecanico.Size = new Size(300, 31);
            cmbMecanico.TabIndex = 1;
            // 
            // btnMostrar
            // 
            btnMostrar.Location = new Point(440, 10);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(180, 30);
            btnMostrar.TabIndex = 2;
            btnMostrar.Text = "Mostrar asignadas";
            btnMostrar.Click += btnMostrar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(640, 10);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(100, 30);
            btnCerrar.TabIndex = 3;
            btnCerrar.Text = "Cerrar";
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lblOrden
            // 
            lblOrden.Location = new Point(20, 55);
            lblOrden.Name = "lblOrden";
            lblOrden.Size = new Size(1000, 30);
            lblOrden.TabIndex = 4;
            lblOrden.Text = "Selecciona una orden de la tabla.";
            // 
            // lblDiagnostico
            // 
            lblDiagnostico.Location = new Point(20, 95);
            lblDiagnostico.Name = "lblDiagnostico";
            lblDiagnostico.Size = new Size(180, 30);
            lblDiagnostico.TabIndex = 5;
            lblDiagnostico.Text = "Diagnóstico:";
            // 
            // txtDiagnostico
            // 
            txtDiagnostico.Location = new Point(20, 125);
            txtDiagnostico.Name = "txtDiagnostico";
            txtDiagnostico.Size = new Size(620, 30);
            txtDiagnostico.TabIndex = 6;
            // 
            // lblHoras
            // 
            lblHoras.Location = new Point(660, 95);
            lblHoras.Name = "lblHoras";
            lblHoras.Size = new Size(180, 30);
            lblHoras.TabIndex = 7;
            lblHoras.Text = "Horas acumuladas:";
            // 
            // txtHoras
            // 
            txtHoras.Location = new Point(660, 125);
            txtHoras.Name = "txtHoras";
            txtHoras.Size = new Size(170, 30);
            txtHoras.TabIndex = 8;
            // 
            // lblActividad
            // 
            lblActividad.Location = new Point(20, 170);
            lblActividad.Name = "lblActividad";
            lblActividad.Size = new Size(180, 30);
            lblActividad.TabIndex = 9;
            lblActividad.Text = "Actividad realizada:";
            // 
            // txtActividad
            // 
            txtActividad.Location = new Point(20, 200);
            txtActividad.Name = "txtActividad";
            txtActividad.Size = new Size(620, 30);
            txtActividad.TabIndex = 10;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(660, 197);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(170, 30);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar trabajo";
            btnGuardar.Click += btnGuardar_Click;
            // 
            // dgvDatos
            // 
            dgvDatos.AllowUserToAddRows = false;
            dgvDatos.AllowUserToDeleteRows = false;
            dgvDatos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDatos.ColumnHeadersHeight = 29;
            dgvDatos.Location = new Point(20, 255);
            dgvDatos.MultiSelect = false;
            dgvDatos.Name = "dgvDatos";
            dgvDatos.ReadOnly = true;
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatos.Size = new Size(1060, 415);
            dgvDatos.TabIndex = 12;
            // 
            // FrmTrabajoMecanico
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 700);
            Controls.Add(lblMecanico);
            Controls.Add(cmbMecanico);
            Controls.Add(btnMostrar);
            Controls.Add(btnCerrar);
            Controls.Add(lblOrden);
            Controls.Add(lblDiagnostico);
            Controls.Add(txtDiagnostico);
            Controls.Add(lblHoras);
            Controls.Add(txtHoras);
            Controls.Add(lblActividad);
            Controls.Add(txtActividad);
            Controls.Add(btnGuardar);
            Controls.Add(dgvDatos);
            Font = new Font("Segoe UI", 10F);
            Name = "FrmTrabajoMecanico";
            Text = "Órdenes asignadas y trabajo realizado";
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
