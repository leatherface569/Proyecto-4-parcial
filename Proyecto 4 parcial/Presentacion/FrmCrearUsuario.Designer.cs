namespace Proyecto_4_parcial.Presentacion
{
    partial class FrmCrearUsuario
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private Label lblUsuario;
        private Label lblClave;
        private Label lblPerfil;
        private Label lblMecanico;
        private TextBox txtUsuario;
        private TextBox txtClave;
        private ComboBox cmbPerfil;
        private ComboBox cmbMecanico;
        private Button btnGuardar;
        private Button btnCerrar;
        private ErrorProvider errorProvider1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTitulo = new Label();
            lblUsuario = new Label();
            lblClave = new Label();
            lblPerfil = new Label();
            lblMecanico = new Label();
            txtUsuario = new TextBox();
            txtClave = new TextBox();
            cmbPerfil = new ComboBox();
            cmbMecanico = new ComboBox();
            btnGuardar = new Button();
            btnCerrar = new Button();
            errorProvider1 = new ErrorProvider(components);
            errorProvider1.ContainerControl = this;
            SuspendLayout();
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "9. Crear usuario";
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(25, 20);
            lblTitulo.Size = new Size(390, 35);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Text = "Usuario (50):";
            lblUsuario.Location = new Point(25, 80);
            lblUsuario.Size = new Size(350, 25);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.MaxLength = 50;
            txtUsuario.Location = new Point(25, 110);
            txtUsuario.Size = new Size(350, 30);

            txtUsuario.TabIndex = 0;
            lblClave.Name = "lblClave";
            lblClave.Text = "Contraseña (8-128):";
            lblClave.Location = new Point(25, 155);
            lblClave.Size = new Size(350, 25);
            txtClave.Name = "txtClave";
            txtClave.MaxLength = 128;
            txtClave.Location = new Point(25, 185);
            txtClave.Size = new Size(350, 30);

            txtClave.UseSystemPasswordChar = true;
            txtClave.TabIndex = 1;
            lblPerfil.Name = "lblPerfil";
            lblPerfil.Text = "Perfil:";
            lblPerfil.Location = new Point(25, 230);
            lblPerfil.Size = new Size(350, 25);
            cmbPerfil.Name = "cmbPerfil";
            cmbPerfil.Location = new Point(25, 260);
            cmbPerfil.Size = new Size(350, 30);
            cmbPerfil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPerfil.TabIndex = 2;
            cmbPerfil.SelectedIndexChanged += cmbPerfil_SelectedIndexChanged;
            lblMecanico.Name = "lblMecanico";
            lblMecanico.Text = "Mecánico de la cuenta:";
            lblMecanico.Location = new Point(25, 305);
            lblMecanico.Size = new Size(350, 25);
            cmbMecanico.Name = "cmbMecanico";
            cmbMecanico.Location = new Point(25, 335);
            cmbMecanico.Size = new Size(350, 30);
            cmbMecanico.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMecanico.TabIndex = 3;
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Text = "Crear usuario";
            btnGuardar.Location = new Point(25, 400);
            btnGuardar.Size = new Size(165, 35);
            btnGuardar.TabIndex = 4;
            btnGuardar.Click += btnGuardar_Click;
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Text = "Cerrar";
            btnCerrar.Location = new Point(210, 400);
            btnCerrar.Size = new Size(165, 35);
            btnCerrar.TabIndex = 5;
            btnCerrar.Click += btnCerrar_Click;
            Controls.Add(lblTitulo);
            Controls.Add(lblUsuario);
            Controls.Add(txtUsuario);
            Controls.Add(lblClave);
            Controls.Add(txtClave);
            Controls.Add(lblPerfil);
            Controls.Add(cmbPerfil);
            Controls.Add(lblMecanico);
            Controls.Add(cmbMecanico);
            Controls.Add(btnGuardar);
            Controls.Add(btnCerrar);
            Font = new Font("Segoe UI", 10F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 470);
            Name = "FrmCrearUsuario";
            Text = "9. Crear usuario";
            StartPosition = FormStartPosition.CenterScreen;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
