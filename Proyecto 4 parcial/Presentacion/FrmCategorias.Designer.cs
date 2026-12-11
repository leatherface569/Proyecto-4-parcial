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
            lblPaso1.AutoSize = true;
            lblPaso1.Name = "lblPaso1";
            lblPaso1.Text = "1. Registra o modifica la categoría";
            lblPaso1.Location = new Point(20, 60);
            lblPaso1.Size = new Size(330, 28);
            lblPaso1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso1.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            Controls.Add(lblPaso1);
            lblPaso2 = new Label();
            lblPaso2.AutoSize = true;
            lblPaso2.Name = "lblPaso2";
            lblPaso2.Text = "2. Muestra y selecciona una categoría";
            lblPaso2.Location = new Point(370, 60);
            lblPaso2.Size = new Size(710, 28);
            lblPaso2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso2.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            Controls.Add(lblPaso2);
            lblNombre.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblNombre.Name = "lblNombre";
            lblNombre.Location = new Point(20, 100);
            lblNombre.Size = new Size(180, 30);
            lblNombre.Text = "Nombre:";
            Controls.Add(lblNombre);
            txtNombre.TabIndex = 1;
            txtNombre.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            txtNombre.Name = "txtNombre";
            txtNombre.MaxLength = 60;
            txtNombre.Location = new Point(20, 127);
            txtNombre.Size = new Size(330, 28);
            Controls.Add(txtNombre);
            lblDescripcion.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Location = new Point(20, 165);
            lblDescripcion.Size = new Size(180, 30);
            lblDescripcion.Text = "Descripción:";
            Controls.Add(lblDescripcion);
            txtDescripcion.TabIndex = 2;
            txtDescripcion.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.MaxLength = 200;
            txtDescripcion.Location = new Point(20, 192);
            txtDescripcion.Size = new Size(330, 28);
            Controls.Add(txtDescripcion);
            btnGuardar.TabIndex = 3;
            btnGuardar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Location = new Point(20, 250);
            btnGuardar.Size = new Size(155, 34);
            btnGuardar.Text = "Guardar";
            btnGuardar.Click += btnGuardar_Click;
            Controls.Add(btnGuardar);
            btnMostrar.TabIndex = 0;
            btnMostrar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Location = new Point(370, 100);
            btnMostrar.Size = new Size(170, 34);
            btnMostrar.Text = "Mostrar todos";
            btnMostrar.Click += btnMostrar_Click;
            Controls.Add(btnMostrar);
            btnBorrar.TabIndex = 4;
            btnBorrar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Location = new Point(195, 250);
            btnBorrar.Size = new Size(155, 34);
            btnBorrar.Text = "Borrar captura";
            btnBorrar.Click += btnBorrar_Click;
            Controls.Add(btnBorrar);
            btnCerrar.TabIndex = 5;
            btnCerrar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Location = new Point(20, 295);
            btnCerrar.Size = new Size(330, 34);
            btnCerrar.Text = "Cerrar";
            btnCerrar.Click += btnCerrar_Click;
            Controls.Add(btnCerrar);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.Location = new Point(370, 150);
            dgvDatos.Size = new Size(710, 510);
            dgvDatos.ReadOnly = true;
            dgvDatos.AllowUserToAddRows = false;
            dgvDatos.AllowUserToDeleteRows = false;
            dgvDatos.MultiSelect = false;
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgvDatos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(dgvDatos);
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(1100, 700);
            Name = "FrmCategorias";
            Text = "6.2 Categorías de refacciones";
            AutoScroll = true;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
