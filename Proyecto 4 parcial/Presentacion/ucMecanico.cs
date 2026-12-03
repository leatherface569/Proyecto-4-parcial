using System.ComponentModel;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class ucMecanico : UserControl
    {
        public ucMecanico() { InitializeComponent(); }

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
        public string Especialidad
        {
            get { return txtEspecialidad.Text; }
            set { txtEspecialidad.Text = value; }
        }

        public bool ValidarCampos()
        {
            bool correcto = ucDatosPersona1.ValidarCampos();
            errorProvider1.Clear();
            if (string.IsNullOrWhiteSpace(txtEspecialidad.Text))
            {
                errorProvider1.SetError(txtEspecialidad, "Este dato es obligatorio.");
                correcto = false;
            }
            return correcto;
        }

        public void Limpiar()
        {
            ucDatosPersona1.Limpiar();
            txtEspecialidad.Clear();
            errorProvider1.Clear();
        }
    }
}
