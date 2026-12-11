using System;
using System.Windows.Forms;
using Proyecto_4_parcial.Modelos;
using Proyecto_4_parcial.Negocio;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class FrmVehiculos : Form
    {
        private TallerServicio negocio = new TallerServicio();
        private int idSeleccionado = 0;
        private bool datosCargados = false;
        private LimiteTexto limiteCaracteristica;
        //Constructor del formulario que inicializa los controles.
        //InitializeComponent crea los controles; aquí se completan las propiedades necesarias para utilizar
        //la ventana.
        public FrmVehiculos()
        {
            InitializeComponent();
            new LimiteTexto(txtSerie);
            new LimiteTexto(txtPlaca);
            new LimiteTexto(txtMarca);
            new LimiteTexto(txtModelo);
            new LimiteTexto(txtBuscar);

            new LimiteTexto(txtAnio, DateTime.Today.Year + 1, 0);
            new LimiteTexto(txtKilometraje, int.MaxValue, 0);
            limiteCaracteristica = new LimiteTexto(txtCaracteristica, int.MaxValue, 0);

            Shown += MostrarAlAbrir;
            cmbTipo.Items.Add("Automóvil");
            cmbTipo.Items.Add("Motocicleta");
            cmbTipo.Items.Add("Camioneta");
            LimpiarCampos();
            dgvDatos.Columns.Add("Id", "Id");
            dgvDatos.Columns.Add("ClienteId", "Id propietario");
            dgvDatos.Columns.Add("Tipo", "Tipo");
            dgvDatos.Columns.Add("NumeroSerie", "Número de serie");
            dgvDatos.Columns.Add("Placa", "Placa");
            dgvDatos.Columns.Add("Marca", "Marca");
            dgvDatos.Columns.Add("Modelo", "Modelo");
            dgvDatos.Columns.Add("Anio", "Año");
            dgvDatos.Columns.Add("Kilometraje", "Kilometraje");
            dgvDatos.Columns["Id"].FillWeight = 45;
            dgvDatos.Columns["ClienteId"].FillWeight = 75;
            dgvDatos.Columns["Tipo"].FillWeight = 100;
            dgvDatos.Columns["NumeroSerie"].FillWeight = 210;
            dgvDatos.Columns["Placa"].FillWeight = 95;
            dgvDatos.Columns["Marca"].FillWeight = 105;
            dgvDatos.Columns["Modelo"].FillWeight = 115;
            dgvDatos.Columns["Anio"].FillWeight = 65;
            dgvDatos.Columns["Kilometraje"].FillWeight = 105;
            dgvDatos.Columns["ClienteId"].HeaderText = "ID cliente";
            dgvDatos.Columns["NumeroSerie"].HeaderText = "Serie (17)";
            dgvDatos.Columns.Add("Activo", "Activo");
        }

        //Constructor del formulario que recibe el servicio de negocio.
        //Recibe la misma instancia de negocio para conservar el usuario y sus permisos al trabajar en este
        //formulario.
        public FrmVehiculos(TallerServicio servicio) : this()
        {
            negocio = servicio;
            CargarClientes(negocio.ObtenerClientes());
        }

        //Boton para validar y guardar los datos capturados.
        //Obtiene los valores capturados y llama a la capa de negocio; los catch muestran el problema si no
        //se completa la operación.
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos() == false)
                return;
            try
            {
                if (ValidarDuplicados(negocio.ObtenerVehiculos(), idSeleccionado) == false)
                    return;
                int? caracteristica = null;
                if (string.IsNullOrWhiteSpace(txtCaracteristica.Text) == false)
                {
                    caracteristica = Convert.ToInt32(txtCaracteristica.Text);
                }

                Vehiculo vehiculo = Vehiculo.Crear(idSeleccionado, ClienteId, Tipo, NumeroSerie.Trim(), Placa.Trim(), Marca.Trim(), Modelo.Trim(), Convert.ToInt32(Anio), Convert.ToInt32(Kilometraje), caracteristica);
                negocio.GuardarVehiculo(vehiculo);
                MessageBox.Show("Vehículo guardado correctamente.");
                idSeleccionado = 0;
                LimpiarCampos();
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
                MessageBox.Show(ex.Message);
            }
        }

        //Boton para consultar los registros y mostrarlos en la tabla.
        //Limpia los resultados anteriores y agrega a la tabla los registros que devuelve la capa de
        //negocio.
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            if (sender == btnMostrar)
                txtBuscar.Clear();

            try
            {
                dgvDatos.Rows.Clear();
                foreach (Vehiculo vehiculo in negocio.ObtenerVehiculos())
                {
                    dgvDatos.Rows.Add(vehiculo.Id, vehiculo.ClienteId, vehiculo.Tipo, vehiculo.NumeroSerie, vehiculo.Placa, vehiculo.Marca, vehiculo.Modelo, vehiculo.Anio, vehiculo.Kilometraje, vehiculo.Activo);
                }
                datosCargados = true;
                FiltrarDatos();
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
                MessageBox.Show(ex.Message);
            }
        }

        //Boton para aplicar el texto de búsqueda a todas las columnas de la tabla.
        //El mismo filtro se ejecuta al escribir y no necesita convertir el texto en un Id.
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            txtBuscar_TextChanged(sender, e);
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
                Vehiculo vehiculo = negocio.ObtenerVehiculo(idSeleccionado);
                ClienteId = vehiculo.ClienteId;
                Tipo = vehiculo.Tipo;
                NumeroSerie = vehiculo.NumeroSerie;
                Placa = vehiculo.Placa;
                Marca = vehiculo.Marca;
                Modelo = vehiculo.Modelo;
                Anio = vehiculo.Anio.ToString();
                Kilometraje = vehiculo.Kilometraje.ToString();
                txtCaracteristica.Text = vehiculo.Caracteristica.ToString();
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
                MessageBox.Show(ex.Message);
            }
        }

        //Boton para dar de baja el registro después de confirmar la operación.
        private void btnDarDeBaja_Click(object sender, EventArgs e)
        {
            try
            {
                negocio.ObtenerVehiculo(idSeleccionado);
                DialogResult respuesta = MessageBox.Show("¿Dar de baja el vehículo?", "Confirmar", MessageBoxButtons.YesNo);
                if (respuesta == DialogResult.Yes)
                {
                    negocio.EliminarVehiculo(idSeleccionado);
                    idSeleccionado = 0;
                    LimpiarCampos();
                    btnMostrar_Click(sender, e);
                    MessageBox.Show("Vehículo dado de baja correctamente.");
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
                MessageBox.Show(ex.Message);
            }
        }

        //Boton para limpiar la captura y quitar la selección actual.
        //Restablece la captura para comenzar otro registro; este botón no elimina filas de la base de
        //datos.
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            idSeleccionado = 0;
            LimpiarCampos();
            txtBuscar.Clear();
            dgvDatos.ClearSelection();
        }

        //Evento para mostrar el dato que corresponde al tipo de vehículo seleccionado.
        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtCaracteristica.Clear();
            limiteCaracteristica.Maximo = int.MaxValue;
            limiteCaracteristica.Minimo = 0;
            txtCaracteristica.MaxLength = 10;
            switch (cmbTipo.Text)
            {
                case "Motocicleta":
                    lblCaracteristica.Text = "Cilindrada (cc):";
                    break;
                case "Camioneta":
                    lblCaracteristica.Text = "Capacidad de carga (kg):";
                    break;
                default:
                    lblCaracteristica.Text = "Número de puertas (2-5):";
                    limiteCaracteristica.Maximo = 5;
                    limiteCaracteristica.Minimo = 2;
                    txtCaracteristica.MaxLength = 1;
                    break;
            }
        }

        //Boton para cerrar el formulario.
        //Cierra esta ventana y permite continuar utilizando el formulario principal.
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private int ClienteId
        {
            get
            {
                if (cmbCliente.SelectedItem == null)
                    return 0;
                Cliente cliente = (Cliente)cmbCliente.SelectedItem;
                return cliente.Id;
            }

            set
            {
                cmbCliente.SelectedIndex = -1;
                foreach (Cliente cliente in cmbCliente.Items)
                {
                    if (cliente.Id == value)
                        cmbCliente.SelectedItem = cliente;
                }
            }
        }

        private string Tipo
        {
            get
            {
                return cmbTipo.Text;
            }

            set
            {
                cmbTipo.SelectedItem = value;
            }
        }

        private string NumeroSerie
        {
            get
            {
                return txtSerie.Text.Trim();
            }

            set
            {
                txtSerie.Text = value;
            }
        }

        private string Placa
        {
            get
            {
                return txtPlaca.Text;
            }

            set
            {
                txtPlaca.Text = value;
            }
        }

        private string Marca
        {
            get
            {
                return txtMarca.Text;
            }

            set
            {
                txtMarca.Text = value;
            }
        }

        private string Modelo
        {
            get
            {
                return txtModelo.Text;
            }

            set
            {
                txtModelo.Text = value;
            }
        }

        private string Anio
        {
            get
            {
                return txtAnio.Text;
            }

            set
            {
                txtAnio.Text = value;
            }
        }

        private string Kilometraje
        {
            get
            {
                return txtKilometraje.Text;
            }

            set
            {
                txtKilometraje.Text = value;
            }
        }

        //Metodo para agregar los propietarios al ComboBox de clientes.
        private void CargarClientes(List<Cliente> clientes)
        {
            cmbCliente.Items.Clear();
            foreach (Cliente cliente in clientes)
                cmbCliente.Items.Add(cliente);
        }

        //Metodo para validar la captura y muestra los errores junto a los campos.
        private bool ValidarCampos()
        {
            bool correcto = true;
            errorProvider1.Clear();
            if (cmbCliente.SelectedItem == null)
            {
                errorProvider1.SetError(cmbCliente, "Selecciona un propietario.");
                correcto = false;
            }

            if (cmbTipo.SelectedIndex == -1)
            {
                errorProvider1.SetError(cmbTipo, "Selecciona un tipo de vehículo.");
                correcto = false;
            }

            if (string.IsNullOrWhiteSpace(txtSerie.Text))
            {
                errorProvider1.SetError(txtSerie, "El número de serie es obligatorio.");
                correcto = false;
            }
            else if (txtSerie.Text.Trim().Length != 17)
            {
                errorProvider1.SetError(txtSerie, "La serie debe tener 17 caracteres. Escribiste " + txtSerie.Text.Trim().Length + ".");
                correcto = false;
            }

            if (string.IsNullOrWhiteSpace(txtPlaca.Text))
            {
                errorProvider1.SetError(txtPlaca, "La placa es obligatoria.");
                correcto = false;
            }
            else if (txtPlaca.Text.Trim().Length < 5 || txtPlaca.Text.Trim().Length > 10)
            {
                errorProvider1.SetError(txtPlaca, "La placa debe tener entre 5 y 10 caracteres.");
                correcto = false;
            }
            else
            {
                string permitidos = "abcdefghijklmnopqrstuvwxyz0123456789-";
                foreach (char caracter in txtPlaca.Text.Trim().ToLower())
                {
                    if (permitidos.Contains(caracter.ToString()) == false)
                    {
                        errorProvider1.SetError(txtPlaca, "La placa solo admite letras, números o guiones.");
                        correcto = false;
                        break;
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(txtMarca.Text))
            {
                errorProvider1.SetError(txtMarca, "La marca es obligatoria.");
                correcto = false;
            }

            if (string.IsNullOrWhiteSpace(txtModelo.Text))
            {
                errorProvider1.SetError(txtModelo, "El modelo es obligatorio.");
                correcto = false;
            }

            int anio;
            if (txtAnio.Text.Length != 4 || int.TryParse(txtAnio.Text, out anio) == false)
            {
                errorProvider1.SetError(txtAnio, "El año debe tener 4 dígitos.");
                correcto = false;
            }
            else if (anio < 1900 || anio > DateTime.Today.Year + 1)
            {
                errorProvider1.SetError(txtAnio, "El año debe estar entre 1900 y " + (DateTime.Today.Year + 1) + ".");
                correcto = false;
            }

            int kilometraje;
            if (int.TryParse(txtKilometraje.Text, out kilometraje) == false)
            {
                errorProvider1.SetError(txtKilometraje, "El kilometraje debe ser un número entero.");
                correcto = false;
            }
            else if (kilometraje < 0)
            {
                errorProvider1.SetError(txtKilometraje, "El kilometraje no puede ser negativo.");
                correcto = false;
            }

            int caracteristica;
            if (string.IsNullOrWhiteSpace(txtCaracteristica.Text) == false)
            {
                if (int.TryParse(txtCaracteristica.Text, out caracteristica) == false || caracteristica <= 0)
                {
                    errorProvider1.SetError(txtCaracteristica, "Escribe un número entero mayor que cero.");
                    correcto = false;
                }
                else if (cmbTipo.Text == "Automóvil" && (caracteristica < 2 || caracteristica > 5))
                {
                    errorProvider1.SetError(txtCaracteristica, "Escribe entre 2 y 5 puertas.");
                    correcto = false;
                }
            }

            return correcto;
        }

        //Metodo para revisar los registros existentes para señalar los datos repetidos.
        private bool ValidarDuplicados(List<Vehiculo> vehiculos, int idSeleccionado)
        {
            bool correcto = true;
            foreach (Vehiculo vehiculo in vehiculos)
            {
                if (vehiculo.Id != idSeleccionado)
                {
                    if (vehiculo.NumeroSerie.ToLower() == txtSerie.Text.Trim().ToLower())
                    {
                        errorProvider1.SetError(txtSerie, "Este número de serie ya está registrado.");
                        correcto = false;
                    }

                    if (vehiculo.Placa.ToLower() == txtPlaca.Text.Trim().ToLower())
                    {
                        errorProvider1.SetError(txtPlaca, "Esta placa ya está registrada.");
                        correcto = false;
                    }
                }
            }

            return correcto;
        }

        //Metodo para limpiar los campos y restablece los valores de la captura.
        private void LimpiarCampos()
        {
            cmbCliente.SelectedIndex = -1;
            cmbTipo.SelectedIndex = 0;
            txtCaracteristica.Clear();
            txtSerie.Clear();
            txtPlaca.Clear();
            txtMarca.Clear();
            txtModelo.Clear();
            txtAnio.Text = DateTime.Today.Year.ToString();
            txtKilometraje.Text = "0";
            errorProvider1.Clear();
        }

        //Evento para cargar la tabla al abrir la vista sin necesitar el botón Mostrar.
        private void MostrarAlAbrir(object sender, EventArgs e)
        {
            if (datosCargados == false && dgvDatos.Rows.Count == 0)
                btnMostrar_Click(sender, e);
        }

        //Evento para actualizar las coincidencias en cada cambio del texto de búsqueda.
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (datosCargados == false)
            {
                btnMostrar_Click(sender, e);
                return;
            }

            idSeleccionado = 0;
            txtSerie.Clear();
            txtPlaca.Clear();
            txtMarca.Clear();
            txtModelo.Clear();
            txtAnio.Clear();
            txtKilometraje.Clear();
            txtCaracteristica.Clear();
            FiltrarDatos();
        }

        //Metodo para buscar en todas las columnas sin consultar la base por cada letra.
        //Al vaciar la búsqueda se vuelven a mostrar las filas; nunca se eliminan registros de la base.
        private void FiltrarDatos()
        {
            string busqueda = txtBuscar.Text.Trim().ToLower();
            dgvDatos.CurrentCell = null;
            foreach (DataGridViewRow fila in dgvDatos.Rows)
            {
                string datos = "";
                foreach (DataGridViewCell celda in fila.Cells)
                    datos += Convert.ToString(celda.FormattedValue) + " ";

                fila.Visible = datos.ToLower().Contains(busqueda);
            }

            dgvDatos.ClearSelection();
        }
    }
}
