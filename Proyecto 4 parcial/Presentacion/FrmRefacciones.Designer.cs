namespace Proyecto_4_parcial.Presentacion
{
    partial class FrmRefacciones
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTituloVista;
        private Label lblPaso1;
        private Label lblPaso2;
        private Label lblPaso3;

        private ErrorProvider errorProvider1;
        private Label lblCantidad;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblMarca;
        private TextBox txtMarca;
        private Label lblCategoria;
        private ComboBox cmbCategoria;
        private Label lblCompra;
        private TextBox txtCompra;
        private Label lblVenta;
        private TextBox txtVenta;
        private Label lblMinimo;
        private TextBox txtMinimo;
        private Button btnGuardar;
        private Button btnMostrar;
        private Button btnBorrar;
        private Button btnDarDeBaja;
        private CheckBox chkBajo;
        private Button btnCerrar;
        private Label lblMovimiento;
        private ComboBox cmbMovimiento;
        private TextBox txtCantidad;
        private Label lblMotivo;
        private TextBox txtMotivo;
        private Button btnMovimiento;
        private Label lblOrden;
        private TextBox txtOrden;
        private Button btnAsignar;
        private Label lblAyuda;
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
            lblCantidad = new Label();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblMarca = new Label();
            txtMarca = new TextBox();
            lblCategoria = new Label();
            cmbCategoria = new ComboBox();
            lblCompra = new Label();
            txtCompra = new TextBox();
            lblVenta = new Label();
            txtVenta = new TextBox();
            lblMinimo = new Label();
            txtMinimo = new TextBox();
            btnGuardar = new Button();
            btnMostrar = new Button();
            btnBorrar = new Button();
            btnDarDeBaja = new Button();
            chkBajo = new CheckBox();
            btnCerrar = new Button();
            lblMovimiento = new Label();
            cmbMovimiento = new ComboBox();
            txtCantidad = new TextBox();
            lblMotivo = new Label();
            txtMotivo = new TextBox();
            btnMovimiento = new Button();
            lblOrden = new Label();
            txtOrden = new TextBox();
            btnAsignar = new Button();
            lblAyuda = new Label();
            dgvDatos = new DataGridView();
            lblTituloVista = new Label();
            lblPaso1 = new Label();
            lblPaso2 = new Label();
            lblPaso3 = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // lblCantidad
            // 
            lblCantidad.Location = new Point(525, 465);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(130, 25);
            lblCantidad.TabIndex = 20;
            lblCantidad.Text = "Cantidad:";
            // 
            // lblNombre
            // 
            lblNombre.Location = new Point(20, 100);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(180, 24);
            lblNombre.TabIndex = 4;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(20, 127);
            txtNombre.MaxLength = 100;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(330, 30);
            txtNombre.TabIndex = 2;
            // 
            // lblMarca
            // 
            lblMarca.Location = new Point(20, 165);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(180, 30);
            lblMarca.TabIndex = 5;
            lblMarca.Text = "Marca:";
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(20, 192);
            txtMarca.MaxLength = 40;
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(330, 30);
            txtMarca.TabIndex = 3;
            // 
            // lblCategoria
            // 
            lblCategoria.Location = new Point(20, 230);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(180, 30);
            lblCategoria.TabIndex = 6;
            lblCategoria.Text = "Categoría:";
            // 
            // cmbCategoria
            // 
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.Location = new Point(20, 257);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(330, 31);
            cmbCategoria.TabIndex = 4;
            // 
            // lblCompra
            // 
            lblCompra.Location = new Point(20, 295);
            lblCompra.Name = "lblCompra";
            lblCompra.Size = new Size(155, 30);
            lblCompra.TabIndex = 7;
            lblCompra.Text = "Precio de compra:";
            // 
            // txtCompra
            // 
            txtCompra.Location = new Point(20, 322);
            txtCompra.MaxLength = 11;
            txtCompra.Name = "txtCompra";
            txtCompra.Size = new Size(155, 30);
            txtCompra.TabIndex = 5;
            // 
            // lblVenta
            // 
            lblVenta.Location = new Point(195, 295);
            lblVenta.Name = "lblVenta";
            lblVenta.Size = new Size(169, 30);
            lblVenta.TabIndex = 8;
            lblVenta.Text = "Precio de venta:";
            // 
            // txtVenta
            // 
            txtVenta.Location = new Point(195, 322);
            txtVenta.MaxLength = 11;
            txtVenta.Name = "txtVenta";
            txtVenta.Size = new Size(155, 30);
            txtVenta.TabIndex = 6;
            // 
            // lblMinimo
            // 
            lblMinimo.Location = new Point(20, 360);
            lblMinimo.Name = "lblMinimo";
            lblMinimo.Size = new Size(180, 30);
            lblMinimo.TabIndex = 9;
            lblMinimo.Text = "Stock mínimo:";
            // 
            // txtMinimo
            // 
            txtMinimo.Location = new Point(20, 387);
            txtMinimo.MaxLength = 10;
            txtMinimo.Name = "txtMinimo";
            txtMinimo.Size = new Size(155, 30);
            txtMinimo.TabIndex = 7;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(20, 440);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(155, 34);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "Guardar";
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnMostrar
            // 
            btnMostrar.Location = new Point(370, 100);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(155, 34);
            btnMostrar.TabIndex = 0;
            btnMostrar.Text = "Mostrar todos";
            btnMostrar.Click += btnMostrar_Click;
            // 
            // btnBorrar
            // 
            btnBorrar.Location = new Point(195, 440);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(155, 34);
            btnBorrar.TabIndex = 9;
            btnBorrar.Text = "Borrar captura";
            btnBorrar.Click += btnBorrar_Click;
            // 
            // btnDarDeBaja
            // 
            btnDarDeBaja.Location = new Point(20, 485);
            btnDarDeBaja.Name = "btnDarDeBaja";
            btnDarDeBaja.Size = new Size(155, 34);
            btnDarDeBaja.TabIndex = 10;
            btnDarDeBaja.Text = "Dar de baja";
            btnDarDeBaja.Click += btnDarDeBaja_Click;
            // 
            // chkBajo
            // 
            chkBajo.Location = new Point(550, 100);
            chkBajo.Name = "chkBajo";
            chkBajo.Size = new Size(240, 30);
            chkBajo.TabIndex = 1;
            chkBajo.Text = "Solo stock bajo";
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(195, 485);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(155, 34);
            btnCerrar.TabIndex = 11;
            btnCerrar.Text = "Cerrar";
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lblMovimiento
            // 
            lblMovimiento.Location = new Point(370, 465);
            lblMovimiento.Name = "lblMovimiento";
            lblMovimiento.Size = new Size(155, 25);
            lblMovimiento.TabIndex = 12;
            lblMovimiento.Text = "Movimiento:";
            // 
            // cmbMovimiento
            // 
            cmbMovimiento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMovimiento.Location = new Point(370, 492);
            cmbMovimiento.Name = "cmbMovimiento";
            cmbMovimiento.Size = new Size(130, 31);
            cmbMovimiento.TabIndex = 12;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(525, 492);
            txtCantidad.MaxLength = 10;
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(100, 30);
            txtCantidad.TabIndex = 13;
            // 
            // lblMotivo
            // 
            lblMotivo.Location = new Point(370, 535);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.Size = new Size(710, 25);
            lblMotivo.TabIndex = 14;
            lblMotivo.Text = "Motivo:";
            // 
            // txtMotivo
            // 
            txtMotivo.Location = new Point(370, 562);
            txtMotivo.MaxLength = 200;
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(710, 30);
            txtMotivo.TabIndex = 14;
            // 
            // btnMovimiento
            // 
            btnMovimiento.Location = new Point(370, 610);
            btnMovimiento.Name = "btnMovimiento";
            btnMovimiento.Size = new Size(205, 34);
            btnMovimiento.TabIndex = 15;
            btnMovimiento.Text = "Registrar movimiento";
            btnMovimiento.Click += btnMovimiento_Click;
            // 
            // lblOrden
            // 
            lblOrden.Location = new Point(600, 610);
            lblOrden.Name = "lblOrden";
            lblOrden.Size = new Size(165, 30);
            lblOrden.TabIndex = 16;
            lblOrden.Text = "O agregar a orden ID:";
            // 
            // txtOrden
            // 
            txtOrden.Location = new Point(770, 610);
            txtOrden.MaxLength = 10;
            txtOrden.Name = "txtOrden";
            txtOrden.Size = new Size(90, 30);
            txtOrden.TabIndex = 16;
            // 
            // btnAsignar
            // 
            btnAsignar.Location = new Point(870, 610);
            btnAsignar.Name = "btnAsignar";
            btnAsignar.Size = new Size(210, 34);
            btnAsignar.TabIndex = 17;
            btnAsignar.Text = "Agregar a orden";
            btnAsignar.Click += btnAsignar_Click;
            // 
            // lblAyuda
            // 
            lblAyuda.Location = new Point(370, 653);
            lblAyuda.Name = "lblAyuda";
            lblAyuda.Size = new Size(710, 38);
            lblAyuda.TabIndex = 18;
            lblAyuda.Text = "Usa la cantidad indicada para el movimiento o para agregar la refacción a una orden.";
            // 
            // dgvDatos
            // 
            dgvDatos.AllowUserToAddRows = false;
            dgvDatos.AllowUserToDeleteRows = false;
            dgvDatos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgvDatos.ColumnHeadersHeight = 29;
            dgvDatos.Location = new Point(370, 145);
            dgvDatos.MultiSelect = false;
            dgvDatos.Name = "dgvDatos";
            dgvDatos.ReadOnly = true;
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatos.Size = new Size(710, 250);
            dgvDatos.TabIndex = 19;
            // 
            // lblTituloVista
            // 
            lblTituloVista.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTituloVista.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTituloVista.Location = new Point(20, 12);
            lblTituloVista.Name = "lblTituloVista";
            lblTituloVista.Size = new Size(1060, 32);
            lblTituloVista.TabIndex = 0;
            lblTituloVista.Text = "6.1 Refacciones e inventario";
            // 
            // lblPaso1
            // 
            lblPaso1.AutoSize = true;
            lblPaso1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso1.Location = new Point(20, 60);
            lblPaso1.Name = "lblPaso1";
            lblPaso1.Size = new Size(193, 23);
            lblPaso1.TabIndex = 1;
            lblPaso1.Text = "1. Registra la refacción";
            // 
            // lblPaso2
            // 
            lblPaso2.AutoSize = true;
            lblPaso2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso2.Location = new Point(370, 60);
            lblPaso2.Name = "lblPaso2";
            lblPaso2.Size = new Size(306, 23);
            lblPaso2.TabIndex = 2;
            lblPaso2.Text = "2. Muestra y selecciona una refacción";
            // 
            // lblPaso3
            // 
            lblPaso3.AutoSize = true;
            lblPaso3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaso3.Location = new Point(370, 425);
            lblPaso3.Name = "lblPaso3";
            lblPaso3.Size = new Size(444, 23);
            lblPaso3.TabIndex = 3;
            lblPaso3.Text = "3. Registra el movimiento de la refacción seleccionada";
            // 
            // FrmRefacciones
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1100, 700);
            Controls.Add(lblTituloVista);
            Controls.Add(lblPaso1);
            Controls.Add(lblPaso2);
            Controls.Add(lblPaso3);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblMarca);
            Controls.Add(txtMarca);
            Controls.Add(lblCategoria);
            Controls.Add(cmbCategoria);
            Controls.Add(lblCompra);
            Controls.Add(txtCompra);
            Controls.Add(lblVenta);
            Controls.Add(txtVenta);
            Controls.Add(lblMinimo);
            Controls.Add(txtMinimo);
            Controls.Add(btnGuardar);
            Controls.Add(btnMostrar);
            Controls.Add(btnBorrar);
            Controls.Add(btnDarDeBaja);
            Controls.Add(chkBajo);
            Controls.Add(btnCerrar);
            Controls.Add(lblMovimiento);
            Controls.Add(cmbMovimiento);
            Controls.Add(txtCantidad);
            Controls.Add(lblMotivo);
            Controls.Add(txtMotivo);
            Controls.Add(btnMovimiento);
            Controls.Add(lblOrden);
            Controls.Add(txtOrden);
            Controls.Add(btnAsignar);
            Controls.Add(lblAyuda);
            Controls.Add(dgvDatos);
            Controls.Add(lblCantidad);
            Font = new Font("Segoe UI", 10F);
            Name = "FrmRefacciones";
            Text = "6.1 Refacciones e inventario";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
