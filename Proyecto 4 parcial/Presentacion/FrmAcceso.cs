using Proyecto_4_parcial.Modelos;
using Proyecto_4_parcial.Negocio;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class FrmAcceso : Form
    {
        //Constructor del formulario que inicializa los controles.
        //InitializeComponent crea los controles; aquí se completan las propiedades necesarias para utilizar
        //la ventana.
        public FrmAcceso()
        {
            InitializeComponent();
            new LimiteTexto(txtUsuario);
            new LimiteTexto(txtClave);

            txtClave.UseSystemPasswordChar = true;
            txtUsuario.MaxLength = 50;
            txtClave.MaxLength = 128;
            AcceptButton = btnIngresar;
            CancelButton = btnCancelar;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
        }

        public UsuarioAplicacion Usuario;
        //Boton para validar los datos de acceso e iniciar la sesión.
        //Valida la captura y solicita la autenticación; solamente devuelve OK cuando el usuario y la
        //contraseña son correctos.
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
                errorProvider1.SetError(txtUsuario, "Escribe el usuario.");
            if (string.IsNullOrWhiteSpace(txtClave.Text))
                errorProvider1.SetError(txtClave, "Escribe la contraseña.");
            if (errorProvider1.HasErrors)
                return;
            try
            {
                SeguridadServicio seguridad = new SeguridadServicio();
                Usuario = seguridad.Autenticar(txtUsuario.Text, txtClave.Text);
                txtClave.Clear();
                DialogResult = DialogResult.OK;
                Close();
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

        //Boton para cancelar el acceso y cerrar el formulario.
        //Devuelve Cancel y cierra el acceso para que el programa no abra la ventana principal.
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
