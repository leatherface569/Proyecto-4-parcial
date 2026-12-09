using Proyecto_4_parcial.Presentacion;
using Proyecto_4_parcial.Negocio;

namespace Proyecto_4_parcial
{
    internal static class Program
    {
        //Metodo para iniciar el acceso y abre el formulario principal con el usuario autenticado.
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            bool cambiarUsuario;
            do
            {
                using FrmAcceso acceso = new FrmAcceso();
                if (acceso.ShowDialog() != DialogResult.OK)
                    return;
                using Form1 principal = new Form1(new TallerServicio(acceso.Usuario));
                Application.Run(principal);
                cambiarUsuario = principal.CambiarUsuario;
            }
            while (cambiarUsuario);
        }
    }
}
