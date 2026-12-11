using Proyecto_4_parcial.Modelos;
using Proyecto_4_parcial.Negocio;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class FrmCrearUsuario : Form
    {
        private TallerServicio negocio = new TallerServicio();

        //Constructor que prepara la captura y permite ver el formulario en el diseñador.
        public FrmCrearUsuario()
        {
            InitializeComponent();
            new LimiteTexto(txtUsuario);
            new LimiteTexto(txtClave);

            cmbPerfil.Items.Add("Administrador");
            cmbPerfil.Items.Add("Recepcion");
            cmbPerfil.Items.Add("Mecanico");
            cmbPerfil.Items.Add("Almacen");
            cmbPerfil.SelectedItem = "Recepcion";
        }

        //Constructor que recibe la sesión para permitir el registro solamente al administrador.
        public FrmCrearUsuario(TallerServicio servicio) : this()
        {
            negocio = servicio;
            negocio.ValidarPermiso("Administrador");
            foreach (Mecanico mecanico in negocio.ObtenerMecanicos())
                cmbMecanico.Items.Add(mecanico);
        }

        //Evento para pedir un mecánico solamente cuando la cuenta pertenece a ese perfil.
        private void cmbPerfil_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMecanico.Visible = cmbPerfil.Text == "Mecanico";
            cmbMecanico.Visible = cmbPerfil.Text == "Mecanico";
            cmbMecanico.SelectedIndex = -1;
            errorProvider1.Clear();
        }

        //Boton para registrar la cuenta y limpiar la captura cuando se guarda correctamente.
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
                errorProvider1.SetError(txtUsuario, "Escribe el usuario.");
            if (string.IsNullOrWhiteSpace(txtClave.Text) || txtClave.Text.Length < 8)
                errorProvider1.SetError(txtClave, "Escribe una contraseña de 8 a 128 caracteres.");
            if (cmbPerfil.Text == "Mecanico" && cmbMecanico.SelectedIndex < 0)
                errorProvider1.SetError(cmbMecanico, "Selecciona un mecánico.");
            if (errorProvider1.HasErrors)
                return;

            try
            {
                int mecanicoId = 0;
                if (cmbPerfil.Text == "Mecanico")
                {
                    Mecanico mecanico = (Mecanico)cmbMecanico.SelectedItem;
                    mecanicoId = mecanico.Id;
                }

                SeguridadServicio seguridad = new SeguridadServicio();
                seguridad.RegistrarUsuario(negocio.UsuarioActual, txtUsuario.Text, txtClave.Text, cmbPerfil.Text, mecanicoId);
                MessageBox.Show("Usuario creado correctamente.");
                txtUsuario.Clear();
                txtClave.Clear();
                cmbPerfil.SelectedItem = "Recepcion";
                txtUsuario.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message);
            }
        }

        //Boton para cerrar la captura de usuarios y regresar al formulario principal.
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
