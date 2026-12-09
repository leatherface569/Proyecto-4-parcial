namespace Proyecto_4_parcial.Presentacion
{
    partial class FrmTrabajoMecanico
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTituloVista;
        private Label lblPaso1;
        private Label lblPaso2;
        private Label lblPaso3;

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
            lblTituloVista = new Label();
            lblTituloVista.Name = "lblTituloVista";
            lblTituloVista.Text = "8. Mi trabajo";
            lblTituloVista.Location = new Point(20, 12);
            lblTituloVista.Size = new Size(1060, 32);
            lblTituloVista.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTituloVista.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblTituloVista);
            lblPaso1 = new Label();
            lblPaso1.Name = "lblPaso1";
            lblPaso1.Text = "1. Selecciona el mecánico y consulta sus órdenes asignadas";
            lblPaso1.Location = new Point(20, 49);
            lblPaso1.Size = new Size(1060, 25);
            lblPaso1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblPaso1);
            lblPaso2 = new Label();
            lblPaso2.Name = "lblPaso2";
            lblPaso2.Text = "2. Selecciona la orden en la que vas a trabajar";
            lblPaso2.Location = new Point(20, 129);
            lblPaso2.Size = new Size(1060, 25);
            lblPaso2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblPaso2);
            lblPaso3 = new Label();
            lblPaso3.Name = "lblPaso3";
            lblPaso3.Text = "3. Registra el diagnóstico, las horas y la actividad realizada";
            lblPaso3.Location = new Point(20, 436);
            lblPaso3.Size = new Size(1060, 25);
            lblPaso3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblPaso3);
            // 
            // lblMecanico
            // 
            lblMecanico.Location = new Point(20, 85);
            lblMecanico.Name = "lblMecanico";
            lblMecanico.Size = new Size(94, 30);
            lblMecanico.TabIndex = 0;
            lblMecanico.Text = "Mecánico:";
            // 
            // cmbMecanico
            // 
            cmbMecanico.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMecanico.Location = new Point(120, 82);
            cmbMecanico.Name = "cmbMecanico";
            cmbMecanico.Size = new Size(300, 31);
            cmbMecanico.TabIndex = 2;
            // 
            // btnMostrar
            // 
            btnMostrar.Location = new Point(440, 80);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(180, 30);
            btnMostrar.TabIndex = 0;
            btnMostrar.Text = "Mostrar asignadas";
            btnMostrar.Click += btnMostrar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(640, 80);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(100, 30);
            btnCerrar.TabIndex = 1;
            btnCerrar.Text = "Cerrar";
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lblOrden
            // 
            lblOrden.Location = new Point(20, 395);
            lblOrden.Name = "lblOrden";
            lblOrden.Size = new Size(1000, 30);
            lblOrden.TabIndex = 4;
            lblOrden.Text = "Selecciona una orden de la tabla.";
            // 
            // lblDiagnostico
            // 
            lblDiagnostico.Location = new Point(20, 475);
            lblDiagnostico.Name = "lblDiagnostico";
            lblDiagnostico.Size = new Size(180, 30);
            lblDiagnostico.TabIndex = 5;
            lblDiagnostico.Text = "Diagnóstico:";
            // 
            // txtDiagnostico
            // 
            txtDiagnostico.Location = new Point(20, 505);
            txtDiagnostico.Name = "txtDiagnostico";
            txtDiagnostico.Size = new Size(620, 30);
            txtDiagnostico.TabIndex = 3;
            // 
            // lblHoras
            // 
            lblHoras.Location = new Point(660, 475);
            lblHoras.Name = "lblHoras";
            lblHoras.Size = new Size(180, 30);
            lblHoras.TabIndex = 7;
            lblHoras.Text = "Horas acumuladas:";
            // 
            // txtHoras
            // 
            txtHoras.Location = new Point(660, 505);
            txtHoras.Name = "txtHoras";
            txtHoras.Size = new Size(170, 30);
            txtHoras.TabIndex = 4;
            // 
            // lblActividad
            // 
            lblActividad.Location = new Point(20, 550);
            lblActividad.Name = "lblActividad";
            lblActividad.Size = new Size(180, 30);
            lblActividad.TabIndex = 9;
            lblActividad.Text = "Actividad realizada:";
            // 
            // txtActividad
            // 
            txtActividad.Location = new Point(20, 580);
            txtActividad.Name = "txtActividad";
            txtActividad.Size = new Size(620, 30);
            txtActividad.TabIndex = 6;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(660, 577);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(170, 30);
            btnGuardar.TabIndex = 5;
            btnGuardar.Text = "Guardar trabajo";
            btnGuardar.Click += btnGuardar_Click;
            // 
            // dgvDatos
            // 
            dgvDatos.AllowUserToAddRows = false;
            dgvDatos.AllowUserToDeleteRows = false;
            dgvDatos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDatos.ColumnHeadersHeight = 29;
            dgvDatos.Location = new Point(20, 165);
            dgvDatos.MultiSelect = false;
            dgvDatos.Name = "dgvDatos";
            dgvDatos.ReadOnly = true;
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatos.Size = new Size(1060, 215);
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
            Text = "8. Mi trabajo";
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
