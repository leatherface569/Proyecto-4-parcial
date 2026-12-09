namespace Proyecto_4_parcial.Presentacion
{
    partial class FrmCategorias
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTituloVista;
        private Label lblPaso1;
        private Label lblPaso2;

        private ErrorProvider errorProvider1;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private Button btnGuardar;
        private Button btnMostrar;
        private Button btnBorrar;
        private Button btnCerrar;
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
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            btnGuardar = new Button();
            btnMostrar = new Button();
            btnBorrar = new Button();
            btnCerrar = new Button();
            dgvDatos = new DataGridView();
            SuspendLayout();
            lblTituloVista = new Label();
            lblTituloVista.Name = "lblTituloVista";
            lblTituloVista.Text = "6.2 Categorías de refacciones";
            lblTituloVista.Location = new Point(20, 12);
            lblTituloVista.Size = new Size(1060, 32);
            lblTituloVista.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTituloVista.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblTituloVista);
            lblPaso1 = new Label();
            lblPaso1.Name = "lblPaso1";
            lblPaso1.Text = "1. Captura y guarda la categoría";
            lblPaso1.Location = new Point(20, 49);
            lblPaso1.Size = new Size(1060, 25);
            lblPaso1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblPaso1);
            lblPaso2 = new Label();
            lblPaso2.Name = "lblPaso2";
            lblPaso2.Text = "2. Consulta las categorías y selecciona una para modificarla";
            lblPaso2.Location = new Point(20, 195);
            lblPaso2.Size = new Size(1060, 25);
            lblPaso2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(lblPaso2);
            lblNombre.Name = "lblNombre";
            lblNombre.Location = new Point(20, 80);
            lblNombre.Size = new Size(180, 30);
            lblNombre.Text = "Nombre:";
            Controls.Add(lblNombre);
            txtNombre.TabIndex = 0;
            txtNombre.Name = "txtNombre";
            txtNombre.Location = new Point(20, 105);
            txtNombre.Size = new Size(300, 30);
            Controls.Add(txtNombre);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Location = new Point(350, 80);
            lblDescripcion.Size = new Size(180, 30);
            lblDescripcion.Text = "Descripción:";
            Controls.Add(lblDescripcion);
            txtDescripcion.TabIndex = 1;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Location = new Point(350, 105);
            txtDescripcion.Size = new Size(600, 30);
            Controls.Add(txtDescripcion);
            btnGuardar.TabIndex = 2;
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Location = new Point(20, 150);
            btnGuardar.Size = new Size(100, 30);
            btnGuardar.Text = "Guardar";
            btnGuardar.Click += btnGuardar_Click;
            Controls.Add(btnGuardar);
            btnMostrar.TabIndex = 3;
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Location = new Point(135, 150);
            btnMostrar.Size = new Size(100, 30);
            btnMostrar.Text = "Mostrar";
            btnMostrar.Click += btnMostrar_Click;
            Controls.Add(btnMostrar);
            btnBorrar.TabIndex = 4;
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Location = new Point(250, 150);
            btnBorrar.Size = new Size(100, 30);
            btnBorrar.Text = "Borrar";
            btnBorrar.Click += btnBorrar_Click;
            Controls.Add(btnBorrar);
            btnCerrar.TabIndex = 5;
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Location = new Point(365, 150);
            btnCerrar.Size = new Size(100, 30);
            btnCerrar.Text = "Cerrar";
            btnCerrar.Click += btnCerrar_Click;
            Controls.Add(btnCerrar);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.Location = new Point(20, 235);
            dgvDatos.Size = new Size(1060, 435);
            dgvDatos.ReadOnly = true;
            dgvDatos.AllowUserToAddRows = false;
            dgvDatos.AllowUserToDeleteRows = false;
            dgvDatos.MultiSelect = false;
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDatos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(dgvDatos);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(1100, 700);
            Name = "FrmCategorias";
            Text = "6.2 Categorías de refacciones";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
