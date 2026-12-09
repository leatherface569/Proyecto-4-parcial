namespace Proyecto_4_parcial.Presentacion
{
    partial class FrmCategorias
    {
        private System.ComponentModel.IContainer components = null;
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
            lblNombre.Name = "lblNombre";
            lblNombre.Location = new Point(20, 20);
            lblNombre.Size = new Size(180, 30);
            lblNombre.Text = "Nombre:";
            Controls.Add(lblNombre);
            txtNombre.Name = "txtNombre";
            txtNombre.Location = new Point(20, 50);
            txtNombre.Size = new Size(300, 30);
            Controls.Add(txtNombre);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Location = new Point(350, 20);
            lblDescripcion.Size = new Size(180, 30);
            lblDescripcion.Text = "Descripción:";
            Controls.Add(lblDescripcion);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Location = new Point(350, 50);
            txtDescripcion.Size = new Size(600, 30);
            Controls.Add(txtDescripcion);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Location = new Point(20, 110);
            btnGuardar.Size = new Size(100, 30);
            btnGuardar.Text = "Guardar";
            btnGuardar.Click += btnGuardar_Click;
            Controls.Add(btnGuardar);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Location = new Point(135, 110);
            btnMostrar.Size = new Size(100, 30);
            btnMostrar.Text = "Mostrar";
            btnMostrar.Click += btnMostrar_Click;
            Controls.Add(btnMostrar);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Location = new Point(250, 110);
            btnBorrar.Size = new Size(100, 30);
            btnBorrar.Text = "Borrar";
            btnBorrar.Click += btnBorrar_Click;
            Controls.Add(btnBorrar);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Location = new Point(365, 110);
            btnCerrar.Size = new Size(100, 30);
            btnCerrar.Text = "Cerrar";
            btnCerrar.Click += btnCerrar_Click;
            Controls.Add(btnCerrar);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.Location = new Point(20, 170);
            dgvDatos.Size = new Size(1060, 500);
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
            Text = "Categorías de refacciones";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
