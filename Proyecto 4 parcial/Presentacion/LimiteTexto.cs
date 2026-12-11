using System.Globalization;

namespace Proyecto_4_parcial.Presentacion
{
    //Aplica los límites del mismo modo al escribir y al pegar dentro de un TextBox.
    public class LimiteTexto
    {
        private TextBox campo;
        private string textoAnterior = "";
        private bool soloNumeros = false;
        private int decimales;

        //Obtiene el signo decimal del equipo: punto o coma.
        private string separador = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

        public decimal Maximo { get; set; }
        public decimal Minimo { get; set; } = 0;

        //Constructor para los campos que solamente tienen un límite de caracteres.
        public LimiteTexto(TextBox texto)
        {
            campo = texto;
            campo.TextChanged += RevisarTexto;
            RevisarTexto(campo, EventArgs.Empty);
        }

        //Constructor para los campos que también tienen un máximo numérico y decimales.
        public LimiteTexto(TextBox texto, decimal maximo, int cantidadDecimales)
        {
            campo = texto;
            Maximo = maximo;
            decimales = cantidadDecimales;
            soloNumeros = true;
            campo.TextChanged += RevisarTexto;
            RevisarTexto(campo, EventArgs.Empty);
        }

        //Evento que limita los caracteres y revisa los números cuando cambia la captura.
        private void RevisarTexto(object sender, EventArgs e)
        {
            if (campo.MaxLength > 0 && campo.Text.Length > campo.MaxLength)
            {
                campo.Text = campo.Text.Substring(0, campo.MaxLength);
                campo.SelectionStart = campo.Text.Length;
                return;
            }

            if (soloNumeros == false)
                return;

            if (campo.Text == "" || (decimales > 0 && campo.Text == separador))
            {
                textoAnterior = campo.Text;
                return;
            }

            try
            {
                ValidarNumero();
                textoAnterior = campo.Text;
            }
            catch (Exception)
            {
                campo.Text = textoAnterior;
                campo.SelectionStart = campo.Text.Length;
            }
        }

        //Metodo que comprueba los caracteres, el rango y la cantidad de cifras decimales.
        private void ValidarNumero()
        {
            string digitos = campo.Text.Replace(separador, "");
            foreach (char caracter in digitos)
            {
                if (char.IsDigit(caracter) == false)
                    throw new ArgumentException();
            }

            decimal numero = Convert.ToDecimal(campo.Text);
            if (numero < Minimo || numero > Maximo)
                throw new ArgumentException();

            string[] partes = campo.Text.Split(separador);
            if (partes.Length > 1)
            {
                if (decimales == 0 || partes[1].Length > decimales)
                    throw new ArgumentException();
            }
        }
    }
}
