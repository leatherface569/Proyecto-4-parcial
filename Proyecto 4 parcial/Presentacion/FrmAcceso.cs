using Proyecto_4_parcial.Modelos;
using Proyecto_4_parcial.Negocio;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class FrmAcceso : Form
    {
        private TallerServicio negocio = new TallerServicio();
        //Constructor del formulario que inicializa los controles.
        public FrmAcceso()
        {
            InitializeComponent();
            txtClave.UseSystemPasswordChar = true;
            txtRepetir.UseSystemPasswordChar = true;
            txtUsuario.MaxLength = 50;
            txtClave.MaxLength = 128;
            txtRepetir.MaxLength = 128;
            AcceptButton = btnIngresar;
            CancelButton = btnCancelar;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
        }

        public UsuarioAplicacion Usuario;

        //Evento para preparar las cuentas de demostración al mostrar el acceso.
        private void FrmAcceso_Shown(object sender, EventArgs e)
        {
            try
            {
                new SeguridadServicio().CrearUsuariosIniciales();
                lblRepetir.Visible = false;
                txtRepetir.Visible = false;
            }
            catch (Exception ex)
            {
                btnIngresar.Enabled = false;
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        //Boton para validar los datos de acceso e iniciar la sesión.
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            if (string.IsNullOrWhiteSpace(txtUsuario.Text)) errorProvider1.SetError(txtUsuario, "Escribe el usuario.");
            if (string.IsNullOrWhiteSpace(txtClave.Text)) errorProvider1.SetError(txtClave, "Escribe la contraseña.");
            if (errorProvider1.HasErrors) return;
            try
            {
                SeguridadServicio seguridad = new SeguridadServicio();
                Usuario = seguridad.Autenticar(txtUsuario.Text, txtClave.Text);
                txtClave.Clear();
                txtRepetir.Clear();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }
        //Boton para cancelar el acceso y cerrar el formulario.
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

    }
}
