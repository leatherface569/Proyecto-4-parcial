using System.ComponentModel;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class ucDatosPersona : UserControl
    {
        public ucDatosPersona() { InitializeComponent(); }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Nombre
        {
            get { return txtNombre.Text; }
            set { txtNombre.Text = value; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Telefono
        {
            get { return txtTelefono.Text; }
            set { txtTelefono.Text = value; }
        }

        public bool ValidarCampos()
        {
            bool correcto = true;
            errorProvider1.Clear();
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "El nombre es obligatorio.");
                correcto = false;
            }
            if (txtTelefono.Text.Length != 10)
            {
                errorProvider1.SetError(txtTelefono, "El teléfono debe tener 10 dígitos.");
                correcto = false;
            }
            else
            {
                foreach (char numero in txtTelefono.Text)
                {
                    if (!char.IsDigit(numero))
                    {
                        errorProvider1.SetError(txtTelefono, "El teléfono solo admite números.");
                        correcto = false;
                        break;
                    }
                }
            }
            return correcto;
        }

        public void Limpiar()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            errorProvider1.Clear();
        }
    }
}
