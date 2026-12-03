using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class ucCliente : UserControl
    {
        public ucCliente() { InitializeComponent(); }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Nombre
        {
            get { return ucDatosPersona1.Nombre; }
            set { ucDatosPersona1.Nombre = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Telefono
        {
            get { return ucDatosPersona1.Telefono; }
            set { ucDatosPersona1.Telefono = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Correo
        {
            get { return txtCorreo.Text; }
            set { txtCorreo.Text = value; }
        }

        // Valida la captura antes de crear el objeto Cliente.
        public bool ValidarCampos()
        {
            bool correcto = ucDatosPersona1.ValidarCampos();
            errorProvider1.Clear();
            if (string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                errorProvider1.SetError(txtCorreo, "El correo es obligatorio.");
                correcto = false;
            }
            else if (!txtCorreo.Text.Contains("@") || !txtCorreo.Text.Contains("."))
            {
                errorProvider1.SetError(txtCorreo, "El correo no es válido.");
                correcto = false;
            }
            return correcto;
        }

        public void Limpiar()
        {
            ucDatosPersona1.Limpiar();
            txtCorreo.Clear();
            errorProvider1.Clear();
        }
    }
}
