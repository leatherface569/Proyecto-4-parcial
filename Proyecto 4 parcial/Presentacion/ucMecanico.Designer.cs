namespace Proyecto_4_parcial.Presentacion
{
    partial class ucMecanico
    {
        private System.ComponentModel.IContainer components = null;
        private ucDatosPersona ucDatosPersona1;
        private ErrorProvider errorProvider1;
        private Label lblEspecialidad;
        private TextBox txtEspecialidad;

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
            lblEspecialidad = new Label();
            txtEspecialidad = new TextBox();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            ucDatosPersona1.Name = "ucDatosPersona1";
            ucDatosPersona1.Location = new Point(0, 0);
            ucDatosPersona1.Size = new Size(515, 90);
            ucDatosPersona1.TabIndex = 0;
            errorProvider1.ContainerControl = this;
            lblEspecialidad.Name = "lblEspecialidad";
            lblEspecialidad.Text = "Especialidad:";
            lblEspecialidad.AutoSize = true;
            lblEspecialidad.Location = new Point(520, 15);
            txtEspecialidad.Name = "txtEspecialidad";
            txtEspecialidad.Location = new Point(520, 40);
            txtEspecialidad.Size = new Size(285, 27);
            txtEspecialidad.TabIndex = 1;
            Controls.Add(ucDatosPersona1);
            Controls.Add(lblEspecialidad);
            Controls.Add(txtEspecialidad);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 10F);
            Name = "ucMecanico";
            Size = new Size(1020, 95);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
