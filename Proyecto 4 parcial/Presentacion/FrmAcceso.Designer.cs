namespace Proyecto_4_parcial.Presentacion
{
    partial class FrmAcceso
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTituloVista;
        private Label lblPaso1;

        private ErrorProvider errorProvider1;
        private Label lblInformacion;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblClave;
        private TextBox txtClave;
        private Button btnIngresar;
        private Button btnCancelar;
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
            lblInformacion = new Label();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblClave = new Label();
            txtClave = new TextBox();
            btnIngresar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            lblTituloVista = new Label();
            lblTituloVista.Name = "lblTituloVista";
            lblTituloVista.Text = "Acceso al taller";
            lblTituloVista.Location = new Point(20, 12);
            lblTituloVista.Size = new Size(370, 32);
            lblTituloVista.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTituloVista.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblTituloVista);
            lblPaso1 = new Label();
            lblPaso1.AutoSize = true;
            lblPaso1.Name = "lblPaso1";
            lblPaso1.Text = "2. Inicia sesión para entrar al sistema";
            lblPaso1.Location = new Point(20, 235);
            lblPaso1.Size = new Size(370, 25);
            lblPaso1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblPaso1);
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // lblInformacion
            // 
            lblInformacion.Location = new Point(25, 55);
            lblInformacion.Name = "lblInformacion";
            lblInformacion.Size = new Size(370, 28);
            lblInformacion.TabIndex = 0;
            lblInformacion.Text = "1. Escribe tu usuario y tu contraseña.";
            // 
            // lblUsuario
            // 
            lblUsuario.Location = new Point(25, 95);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(180, 30);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Usuario:";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(25, 123);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.MaxLength = 50;
            txtUsuario.Size = new Size(350, 30);
            txtUsuario.TabIndex = 0;
            // 
            // lblClave
            // 
            lblClave.Location = new Point(25, 165);
            lblClave.Name = "lblClave";
            lblClave.Size = new Size(180, 30);
            lblClave.TabIndex = 3;
            lblClave.Text = "Contraseña (8-128):";
            // 
            // txtClave
            // 
            txtClave.Location = new Point(25, 193);
            txtClave.Name = "txtClave";
            txtClave.MaxLength = 128;
            txtClave.Size = new Size(350, 30);
            txtClave.TabIndex = 1;
            // 
            // btnIngresar
            // 
            btnIngresar.Location = new Point(25, 273);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(170, 35);
            btnIngresar.TabIndex = 2;
            btnIngresar.Text = "Iniciar sesión";
            btnIngresar.Click += btnIngresar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(210, 273);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(165, 35);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmAcceso
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(410, 340);
            Controls.Add(lblInformacion);
            Controls.Add(lblUsuario);
            Controls.Add(txtUsuario);
            Controls.Add(lblClave);
            Controls.Add(txtClave);
            Controls.Add(btnIngresar);
            Controls.Add(btnCancelar);
            Font = new Font("Segoe UI", 10F);
            Name = "FrmAcceso";
            Text = "Acceso al taller";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
