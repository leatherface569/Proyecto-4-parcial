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
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // lblInformacion
            // 
            lblInformacion.Location = new Point(25, 20);
            lblInformacion.Name = "lblInformacion";
            lblInformacion.Size = new Size(370, 28);
            lblInformacion.TabIndex = 0;
            lblInformacion.Text = "Inicia sesión para entrar al taller.";
            // 
            // lblUsuario
            // 
            lblUsuario.Location = new Point(25, 71);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(180, 30);
            lblUsuario.TabIndex = 1;
            lblUsuario.Text = "Usuario:";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(25, 99);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(350, 30);
            txtUsuario.TabIndex = 2;
            // 
            // lblClave
            // 
            lblClave.Location = new Point(25, 141);
            lblClave.Name = "lblClave";
            lblClave.Size = new Size(180, 30);
            lblClave.TabIndex = 3;
            lblClave.Text = "Contraseña (8-128):";
            // 
            // txtClave
            // 
            txtClave.Location = new Point(25, 171);
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(350, 30);
            txtClave.TabIndex = 4;
            // 
            // btnIngresar
            // 
            btnIngresar.Location = new Point(25, 221);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(170, 35);
            btnIngresar.TabIndex = 5;
            btnIngresar.Text = "Iniciar sesión";
            btnIngresar.Click += btnIngresar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(210, 221);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(165, 35);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "Cancelar";
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmAcceso
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(410, 315);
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
