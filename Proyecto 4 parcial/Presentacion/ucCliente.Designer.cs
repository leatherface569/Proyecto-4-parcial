namespace Proyecto_4_parcial.Presentacion
{
    partial class ucCliente
    {
        private System.ComponentModel.IContainer components = null;
        private ucDatosPersona ucDatosPersona1;
        private ErrorProvider errorProvider1;
        private Label lblCorreo;
        private TextBox txtCorreo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            ucDatosPersona1 = new ucDatosPersona();
            errorProvider1 = new ErrorProvider(components);
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            ucDatosPersona1.Name = "ucDatosPersona1";
            ucDatosPersona1.Location = new Point(0, 0);
            ucDatosPersona1.Size = new Size(515, 90);
            ucDatosPersona1.TabIndex = 0;
            errorProvider1.ContainerControl = this;
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Text = "Correo:";
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(520, 15);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Location = new Point(520, 40);
            txtCorreo.Size = new Size(285, 27);
            txtCorreo.TabIndex = 1;
            Controls.Add(ucDatosPersona1);
            Controls.Add(lblCorreo);
            Controls.Add(txtCorreo);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 10F);
            Name = "ucCliente";
            Size = new Size(1020, 95);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
