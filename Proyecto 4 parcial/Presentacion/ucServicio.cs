using System.ComponentModel;

namespace Proyecto_4_parcial.Presentacion
{
    public partial class ucServicio : UserControl
    {
        public ucServicio() { InitializeComponent(); }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Nombre
        {
            get { return txtNombre.Text; }
            set { txtNombre.Text = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Descripcion
        {
            get { return txtDescripcion.Text; }
            set { txtDescripcion.Text = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Precio
        {
            get { return txtPrecio.Text; }
            set { txtPrecio.Text = value; }
        }

        public bool ValidarCampos()
        {
            bool correcto = true;
            errorProvider1.Clear();
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "Este dato es obligatorio.");
                correcto = false;
            }
            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                errorProvider1.SetError(txtDescripcion, "Este dato es obligatorio.");
                correcto = false;
            }
            try
            {
                decimal precio = Convert.ToDecimal(txtPrecio.Text);
                if (precio <= 0) throw new ArgumentException("El precio debe ser mayor que cero.");
            }
            catch (Exception)
            {
                errorProvider1.SetError(txtPrecio, "Escribe un precio mayor que cero.");
                correcto = false;
            }
            return correcto;
        }

        public void Limpiar()
        {
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtPrecio.Clear();
            errorProvider1.Clear();
        }
    }
}
