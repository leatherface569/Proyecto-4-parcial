namespace Proyecto_4_parcial.Presentacion
{
    partial class FrmAcceso
    {
        private System.ComponentModel.IContainer components = null;
        private ErrorProvider errorProvider1;
        private Label lblInformacion;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblClave;
        private TextBox txtClave;
        private Label lblRepetir;
        private TextBox txtRepetir;
        private Button btnIngresar;
        private Button btnCancelar;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            errorProvider1 = new ErrorProvider(components);
            errorProvider1.ContainerControl = this;
            lblInformacion = new Label();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblClave = new Label();
            txtClave = new TextBox();
            lblRepetir = new Label();
            txtRepetir = new TextBox();
            btnIngresar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            lblInformacion.Name = "lblInformacion";
            lblInformacion.Location = new Point(25, 20);
            lblInformacion.Size = new Size(370, 70);
            lblInformacion.Text = "Inicia sesión para entrar al taller.";
            Controls.Add(lblInformacion);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Location = new Point(25, 100);
            lblUsuario.Size = new Size(180, 30);
            lblUsuario.Text = "Usuario:";
            Controls.Add(lblUsuario);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Location = new Point(25, 128);
            txtUsuario.Size = new Size(350, 30);
            Controls.Add(txtUsuario);
            lblClave.Name = "lblClave";
            lblClave.Location = new Point(25, 170);
            lblClave.Size = new Size(180, 30);
            lblClave.Text = "Contraseña (8-128):";
            Controls.Add(lblClave);
            txtClave.Name = "txtClave";
            txtClave.Location = new Point(25, 200);
            txtClave.Size = new Size(350, 30);
            Controls.Add(txtClave);
            lblRepetir.Name = "lblRepetir";
            lblRepetir.Location = new Point(25, 240);
            lblRepetir.Size = new Size(180, 30);
            lblRepetir.Text = "Repetir contraseña:";
            Controls.Add(lblRepetir);
            txtRepetir.Name = "txtRepetir";
            txtRepetir.Location = new Point(25, 270);
            txtRepetir.Size = new Size(350, 30);
            Controls.Add(txtRepetir);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Location = new Point(25, 325);
            btnIngresar.Size = new Size(170, 35);
            btnIngresar.Text = "Iniciar sesión";
            btnIngresar.Click += btnIngresar_Click;
            Controls.Add(btnIngresar);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Location = new Point(210, 325);
            btnCancelar.Size = new Size(165, 35);
            btnCancelar.Text = "Cancelar";
            btnCancelar.Click += btnCancelar_Click;
            Controls.Add(btnCancelar);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(410, 390);
            Name = "FrmAcceso";
            Text = "Acceso al taller";
            Shown += FrmAcceso_Shown;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
