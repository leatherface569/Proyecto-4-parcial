namespace Proyecto_4_parcial.Presentacion
{
    partial class ucOrden
    {
        private System.ComponentModel.IContainer components = null;
        private ErrorProvider errorProvider1;
        private Label lblCliente;
        private ComboBox cmbCliente;
        private Label lblVehiculo;
        private ComboBox cmbVehiculo;
        private Label lblMecanico;
        private ComboBox cmbMecanico;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            errorProvider1 = new ErrorProvider(components);
            lblCliente = new Label();
            cmbCliente = new ComboBox();
            lblVehiculo = new Label();
            cmbVehiculo = new ComboBox();
            lblMecanico = new Label();
            cmbMecanico = new ComboBox();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            errorProvider1.ContainerControl = this;
            lblCliente.Name = "lblCliente";
            lblCliente.Text = "Cliente:";
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(18, 12);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Location = new Point(18, 40);
            cmbCliente.Size = new Size(285, 25);
            cmbCliente.TabIndex = 0;
            Controls.Add(lblCliente);
            Controls.Add(cmbCliente);
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            lblVehiculo.Name = "lblVehiculo";
            lblVehiculo.Text = "Vehículo:";
            lblVehiculo.AutoSize = true;
            lblVehiculo.Location = new Point(333, 12);
            cmbVehiculo.Name = "cmbVehiculo";
            cmbVehiculo.Location = new Point(333, 40);
            cmbVehiculo.Size = new Size(285, 25);
            cmbVehiculo.TabIndex = 2;
            Controls.Add(lblVehiculo);
            Controls.Add(cmbVehiculo);
            cmbVehiculo.DropDownStyle = ComboBoxStyle.DropDownList;
            lblMecanico.Name = "lblMecanico";
            lblMecanico.Text = "Mecánico:";
            lblMecanico.AutoSize = true;
            lblMecanico.Location = new Point(648, 12);
            cmbMecanico.Name = "cmbMecanico";
            cmbMecanico.Location = new Point(648, 40);
            cmbMecanico.Size = new Size(285, 25);
            cmbMecanico.TabIndex = 4;
            Controls.Add(lblMecanico);
            Controls.Add(cmbMecanico);
            cmbMecanico.DropDownStyle = ComboBoxStyle.DropDownList;
            lblFecha.Name = "lblFecha";
            lblFecha.Text = "Fecha:";
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(18, 85);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Location = new Point(18, 113);
            dtpFecha.Size = new Size(285, 25);
            dtpFecha.TabIndex = 6;
            Controls.Add(lblFecha);
            Controls.Add(dtpFecha);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Text = "Motivo de ingreso:";
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(333, 85);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Location = new Point(333, 113);
            txtDescripcion.Size = new Size(600, 25);
            txtDescripcion.TabIndex = 7;
            Controls.Add(lblDescripcion);
            Controls.Add(txtDescripcion);
            cmbVehiculo.DisplayMember = "Placa";
            cmbCliente.SelectedIndexChanged += cmbCliente_SelectedIndexChanged;
            dtpFecha.Format = DateTimePickerFormat.Short;
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 10F);
            Name = "ucOrden";
            Size = new Size(1000, 165);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
