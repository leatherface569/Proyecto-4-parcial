namespace Proyecto_4_parcial.Presentacion
{
    partial class ucDatosPersona
    {
        private System.ComponentModel.IContainer components = null;
        private ErrorProvider errorProvider1;
        private Label lblNombre;
        private Label lblTelefono;
        private TextBox txtNombre;
        private TextBox txtTelefono;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            errorProvider1 = new ErrorProvider(components);
            lblNombre = new Label();
            lblTelefono = new Label();
            txtNombre = new TextBox();
            txtTelefono = new TextBox();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            errorProvider1.ContainerControl = this;
            lblNombre.Name = "lblNombre";
            lblNombre.Text = "Nombre:";
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(20, 15);
            txtNombre.Name = "txtNombre";
            txtNombre.Location = new Point(20, 40);
            txtNombre.Size = new Size(225, 27);
            txtNombre.TabIndex = 0;
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Text = "Teléfono (10):";
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(270, 15);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Location = new Point(270, 40);
            txtTelefono.Size = new Size(225, 27);
            txtTelefono.MaxLength = 10;
            txtTelefono.TabIndex = 1;
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblTelefono);
            Controls.Add(txtTelefono);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 10F);
            Name = "ucDatosPersona";
            Size = new Size(515, 90);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
