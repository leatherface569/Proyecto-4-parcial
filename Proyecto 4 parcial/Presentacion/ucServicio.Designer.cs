namespace Proyecto_4_parcial.Presentacion
{
    partial class ucServicio
    {
        private System.ComponentModel.IContainer components = null;
        private ErrorProvider errorProvider1;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Label lblPrecio;
        private TextBox txtPrecio;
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
            txtNombre = new TextBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            lblPrecio = new Label();
            txtPrecio = new TextBox();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            errorProvider1.ContainerControl = this;
            lblNombre.Name = "lblNombre";
            lblNombre.Text = "Nombre:";
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(18, 12);
            txtNombre.Name = "txtNombre";
            txtNombre.Location = new Point(18, 40);
            txtNombre.Size = new Size(285, 25);
            txtNombre.TabIndex = 0;
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Text = "Descripción:";
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(333, 12);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Location = new Point(333, 40);
            txtDescripcion.Size = new Size(285, 25);
            txtDescripcion.TabIndex = 1;
            Controls.Add(lblDescripcion);
            Controls.Add(txtDescripcion);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Text = "Precio:";
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(648, 12);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Location = new Point(648, 40);
            txtPrecio.Size = new Size(285, 25);
            txtPrecio.TabIndex = 2;
            Controls.Add(lblPrecio);
            Controls.Add(txtPrecio);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 10F);
            Name = "ucServicio";
            Size = new Size(1000, 90);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
