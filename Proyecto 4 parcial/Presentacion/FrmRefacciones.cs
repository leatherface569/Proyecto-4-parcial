using Proyecto_4_parcial.Modelos;
using Proyecto_4_parcial.Negocio;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class FrmRefacciones : Form
    {
        private TallerServicio negocio = new TallerServicio();
        //Constructor del formulario que inicializa los controles.
        //InitializeComponent crea los controles; aquí se completan las propiedades necesarias para utilizar
        //la ventana.
        public FrmRefacciones()
        {
            InitializeComponent();
            new LimiteTexto(txtNombre);
            new LimiteTexto(txtMarca);
            new LimiteTexto(txtMotivo);

            new LimiteTexto(txtCompra, 99999999.99m, 2);
            new LimiteTexto(txtVenta, 99999999.99m, 2);
            new LimiteTexto(txtMinimo, int.MaxValue, 0);
            new LimiteTexto(txtCantidad, int.MaxValue, 0);
            new LimiteTexto(txtOrden, int.MaxValue, 0);

            cmbMovimiento.Items.Add("Entrada");
            cmbMovimiento.Items.Add("Salida");
            cmbMovimiento.SelectedIndex = 0;
            txtNombre.MaxLength = 100;
            txtMarca.MaxLength = 40;
            txtMotivo.MaxLength = 200;
            dgvDatos.Columns.Add("Id", "ID");
            dgvDatos.Columns.Add("Nombre", "Refacción");
            dgvDatos.Columns.Add("Marca", "Marca");
            dgvDatos.Columns.Add("Categoria", "ID categoría");
            dgvDatos.Columns.Add("Compra", "Compra");
            dgvDatos.Columns.Add("Venta", "Venta");
            dgvDatos.Columns.Add("Stock", "Stock");
            dgvDatos.Columns.Add("Minimo", "Mínimo");
            dgvDatos.Columns.Add("Alerta", "Alerta");
            dgvDatos.Columns.Add("Valor", "Valor a costo");
            dgvDatos.Columns["Valor"].DefaultCellStyle.Format = "C2";
            dgvDatos.Columns["Id"].FillWeight = 45;
            dgvDatos.Columns["Nombre"].FillWeight = 230;
            dgvDatos.Columns["Marca"].FillWeight = 130;
            dgvDatos.Columns["Stock"].FillWeight = 70;
            dgvDatos.Columns["Minimo"].FillWeight = 70;
            dgvDatos.Columns["Minimo"].MinimumWidth = 90;
            dgvDatos.Columns["Categoria"].HeaderText = "Categoría";
            dgvDatos.Columns["Compra"].DefaultCellStyle.Format = "C2";
            dgvDatos.Columns["Venta"].DefaultCellStyle.Format = "C2";
            dgvDatos.CellClick += dgvDatos_CellClick;
        }

        private int idSeleccionado;
        //Constructor del formulario que recibe el servicio de negocio.
        //Recibe la misma instancia de negocio para conservar el usuario y sus permisos al trabajar en este
        //formulario.
        public FrmRefacciones(TallerServicio servicio) : this()
        {
            negocio = servicio;
            foreach (CategoriaRefaccion categoria in negocio.ObtenerCategorias())
                cmbCategoria.Items.Add(categoria);
        }

        //Boton para validar y guardar los datos capturados.
        //Obtiene los valores capturados y llama a la capa de negocio; los catch muestran el problema si no
        //se completa la operación.
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            if (cmbCategoria.SelectedIndex < 0)
                errorProvider1.SetError(cmbCategoria, "Selecciona una categoría.");
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
                errorProvider1.SetError(txtNombre, "Escribe el nombre.");
            if (string.IsNullOrWhiteSpace(txtMarca.Text))
                errorProvider1.SetError(txtMarca, "Escribe la marca.");
            decimal compra, venta;
            int minimo;
            if (decimal.TryParse(txtCompra.Text, out compra) == false || compra < 0)
                errorProvider1.SetError(txtCompra, "Escribe un precio válido.");
            if (decimal.TryParse(txtVenta.Text, out venta) == false || venta < 0)
                errorProvider1.SetError(txtVenta, "Escribe un precio válido.");
            if (int.TryParse(txtMinimo.Text, out minimo) == false || minimo < 0)
                errorProvider1.SetError(txtMinimo, "Escribe un mínimo válido.");
            if (errorProvider1.HasErrors)
                return;
            try
            {
                Refaccion refaccion = new Refaccion();
                refaccion.Id = idSeleccionado;
                refaccion.Nombre = txtNombre.Text.Trim();
                refaccion.Marca = txtMarca.Text.Trim();
                CategoriaRefaccion categoria = (CategoriaRefaccion)cmbCategoria.SelectedItem;
                refaccion.CategoriaId = categoria.Id;
                refaccion.PrecioCompra = compra;
                refaccion.PrecioVenta = venta;
                refaccion.StockMinimo = minimo;
                negocio.GuardarRefaccion(refaccion);
                MessageBox.Show("Refacción guardada.");
                btnBorrar_Click(sender, e);
                btnMostrar_Click(sender, e);
            }
            catch (FormatException)
            {
                MessageBox.Show("Revisa los campos numéricos. Escribe un número válido y no dejes el campo vacío.");
            }
            catch (OverflowException)
            {
                MessageBox.Show("El número es demasiado grande. Escribe uno dentro del rango permitido.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        //Boton para consultar los registros y mostrarlos en la tabla.
        //Limpia los resultados anteriores y agrega a la tabla los registros que devuelve la capa de
        //negocio.
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            try
            {
                dgvDatos.Rows.Clear();
                foreach (Refaccion refaccion in negocio.ObtenerRefacciones())
                {
                    string estado = "Suficiente";
                    if (refaccion.Stock <= refaccion.StockMinimo)
                    {
                        estado = "Stock bajo";
                    }

                    if (chkBajo.Checked == false || refaccion.Stock <= refaccion.StockMinimo)
                    {
                        dgvDatos.Rows.Add(refaccion.Id, refaccion.Nombre, refaccion.Marca, refaccion.CategoriaId, refaccion.PrecioCompra, refaccion.PrecioVenta, refaccion.Stock, refaccion.StockMinimo, estado, refaccion.ValorInventario);
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Revisa los campos numéricos. Escribe un número válido y no dejes el campo vacío.");
            }
            catch (OverflowException)
            {
                MessageBox.Show("El número es demasiado grande. Escribe uno dentro del rango permitido.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        //Boton para registrar la entrada o salida de la refacción seleccionada.
        //Lee la refacción, cantidad y motivo; negocio solicita a SQL Server registrar el movimiento y
        //actualizar el stock.
        private void btnMovimiento_Click(object sender, EventArgs e)
        {
            try
            {
                int cantidad = Convert.ToInt32(txtCantidad.Text);
                if (cantidad <= 0)
                    throw new ArgumentException("Escribe una cantidad positiva.");
                if (cmbMovimiento.Text == "Salida")
                    cantidad = -cantidad;
                negocio.RegistrarMovimiento(idSeleccionado, cantidad, txtMotivo.Text);
                MessageBox.Show("Movimiento registrado.");
                btnMostrar_Click(sender, e);
            }
            catch (FormatException)
            {
                MessageBox.Show("Escribe una cantidad válida para el movimiento.");
            }
            catch (OverflowException)
            {
                MessageBox.Show("El número es demasiado grande. Escribe uno dentro del rango permitido.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        //Boton para asignar el registro seleccionado a la orden indicada.
        //Utiliza el Id de una orden ya guardada, el mecánico seleccionado y su actividad para registrar la
        //asignación.
        private void btnAsignar_Click(object sender, EventArgs e)
        {
            try
            {
                negocio.AgregarRefaccionOrden(Convert.ToInt32(txtOrden.Text), idSeleccionado, Convert.ToInt32(txtCantidad.Text));
                MessageBox.Show("Refacción agregada a la orden y stock actualizado.");
                btnMostrar_Click(sender, e);
            }
            catch (FormatException)
            {
                MessageBox.Show("Escribe un ID de orden válido, solo con números.");
            }
            catch (OverflowException)
            {
                MessageBox.Show("El número es demasiado grande. Escribe uno dentro del rango permitido.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        //Boton para dar de baja el registro después de confirmar la operación.
        private void btnDarDeBaja_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("¿Dar de baja la refacción seleccionada?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    negocio.EliminarRefaccion(idSeleccionado);
                    btnBorrar_Click(sender, e);
                    btnMostrar_Click(sender, e);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Revisa los campos numéricos. Escribe un número válido y no dejes el campo vacío.");
            }
            catch (OverflowException)
            {
                MessageBox.Show("El número es demasiado grande. Escribe uno dentro del rango permitido.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        //Evento para cargar los datos del registro seleccionado en la tabla.
        //Lee el Id de la fila seleccionada y carga sus datos para consultarlos o modificarlos sin crear
        //otro registro.
        private void dgvDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            try
            {
                idSeleccionado = Convert.ToInt32(dgvDatos.Rows[e.RowIndex].Cells[0].Value);
                foreach (Refaccion refaccion in negocio.ObtenerRefacciones())
                {
                    if (refaccion.Id == idSeleccionado)
                    {
                        txtNombre.Text = refaccion.Nombre;
                        txtMarca.Text = refaccion.Marca;
                        txtCompra.Text = refaccion.PrecioCompra.ToString();
                        txtVenta.Text = refaccion.PrecioVenta.ToString();
                        txtMinimo.Text = refaccion.StockMinimo.ToString();
                        foreach (CategoriaRefaccion categoria in cmbCategoria.Items)
                            if (categoria.Id == refaccion.CategoriaId)
                                cmbCategoria.SelectedItem = categoria;
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Revisa los campos numéricos. Escribe un número válido y no dejes el campo vacío.");
            }
            catch (OverflowException)
            {
                MessageBox.Show("El número es demasiado grande. Escribe uno dentro del rango permitido.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        //Boton para limpiar la captura y quitar la selección actual.
        //Restablece la captura para comenzar otro registro; este botón no elimina filas de la base de
        //datos.
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            idSeleccionado = 0;
            txtNombre.Clear();
            txtMarca.Clear();
            txtCompra.Clear();
            txtVenta.Clear();
            txtMinimo.Clear();
            txtCantidad.Clear();
            txtMotivo.Clear();
            txtOrden.Clear();
            cmbCategoria.SelectedIndex = -1;
        }

        //Boton para cerrar el formulario.
        //Cierra esta ventana y permite continuar utilizando el formulario principal.
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
