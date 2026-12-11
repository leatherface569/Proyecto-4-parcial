using Proyecto_4_parcial.Negocio;
using Proyecto_4_parcial.Presentacion;

namespace Proyecto_4_parcial
{
    public partial class Form1 : Form
    {
        private TallerServicio negocio = new TallerServicio();
        //Constructor del formulario que inicializa los controles.
        //InitializeComponent crea los controles; aquí se completan las propiedades necesarias para utilizar
        //la ventana.
        public Form1()
        {
            InitializeComponent();
        }

        //Evento para abrir el módulo y activar su ventana si ya está abierta.
        private void clientesMenu_Click(object sender, EventArgs e)
        {
            try
            {
                negocio.ValidarPermiso("Recepcion");
                foreach (Form abierto in MdiChildren)
                {
                    if (abierto is FrmClientes)
                    {
                        abierto.Activate();
                        return;
                    }

                    abierto.Close();
                }

                FrmClientes formulario = new FrmClientes(negocio);
                formulario.MdiParent = this;
                formulario.Show();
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

        //Evento para abrir el módulo y activar su ventana si ya está abierta.
        private void vehiculosMenu_Click(object sender, EventArgs e)
        {
            try
            {
                negocio.ValidarPermiso("Recepcion");
                foreach (Form abierto in MdiChildren)
                {
                    if (abierto is FrmVehiculos)
                    {
                        abierto.Activate();
                        return;
                    }

                    abierto.Close();
                }

                FrmVehiculos formulario = new FrmVehiculos(negocio);
                formulario.MdiParent = this;
                formulario.Show();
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

        //Evento para abrir el módulo y activar su ventana si ya está abierta.
        private void serviciosMenu_Click(object sender, EventArgs e)
        {
            try
            {
                negocio.ValidarPermiso("Recepcion");
                foreach (Form abierto in MdiChildren)
                {
                    if (abierto is FrmServicios)
                    {
                        abierto.Activate();
                        return;
                    }

                    abierto.Close();
                }

                FrmServicios formulario = new FrmServicios(negocio);
                formulario.MdiParent = this;
                formulario.Show();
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

        //Evento para abrir el módulo y activar su ventana si ya está abierta.
        private void mecanicosMenu_Click(object sender, EventArgs e)
        {
            try
            {
                negocio.ValidarPermiso("Recepcion");
                foreach (Form abierto in MdiChildren)
                {
                    if (abierto is FrmMecanicos)
                    {
                        abierto.Activate();
                        return;
                    }

                    abierto.Close();
                }

                FrmMecanicos formulario = new FrmMecanicos(negocio);
                formulario.MdiParent = this;
                formulario.Show();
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

        //Evento para abrir el módulo y activar su ventana si ya está abierta.
        private void capturarOrdenMenu_Click(object sender, EventArgs e)
        {
            try
            {
                negocio.ValidarPermiso("Recepcion");
                foreach (Form abierto in MdiChildren)
                {
                    if (abierto is FrmOrdenes)
                    {
                        abierto.Activate();
                        return;
                    }

                    abierto.Close();
                }

                FrmOrdenes formulario = new FrmOrdenes(negocio);
                formulario.MdiParent = this;
                formulario.Show();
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

        //Evento para abrir el módulo y activar su ventana si ya está abierta.
        private void consultarOrdenesMenu_Click(object sender, EventArgs e)
        {
            try
            {
                negocio.ValidarPermiso("Recepcion");
                foreach (Form abierto in MdiChildren)
                {
                    if (abierto is FrmConsultaOrdenes)
                    {
                        abierto.Activate();
                        return;
                    }

                    abierto.Close();
                }

                FrmConsultaOrdenes formulario = new FrmConsultaOrdenes(negocio);
                formulario.MdiParent = this;
                formulario.Show();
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

        public bool CambiarUsuario;
        //Constructor del formulario que recibe el servicio de negocio.
        //Recibe la misma instancia de negocio para conservar el usuario y sus permisos al trabajar en este
        //formulario.
        public Form1(TallerServicio servicio) : this()
        {
            negocio = servicio;
            string perfil = negocio.UsuarioActual.Perfil;
            bool administrador = perfil == "Administrador";
            crearUsuarioMenu.Visible = administrador;
            bool recepcion = administrador || perfil == "Recepcion";
            clientesMenu.Enabled = recepcion;
            vehiculosMenu.Enabled = recepcion;
            serviciosMenu.Enabled = recepcion;
            mecanicosMenu.Enabled = recepcion;
            ordenesMenu.Enabled = recepcion;
            inventarioMenu.Enabled = administrador || perfil == "Almacen";
            reportesMenu.Enabled = recepcion || perfil == "Almacen";
            trabajoMenu.Enabled = administrador || perfil == "Mecanico";
            Text = "Taller mecánico - " + negocio.UsuarioActual.NombreUsuario + " (" + perfil + ")";
        }

        //Evento para abrir el módulo y activar su ventana si ya está abierta.
        private void refaccionesMenu_Click(object sender, EventArgs e)
        {
            try
            {
                negocio.ValidarPermiso("Almacen");
                foreach (Form abierto in MdiChildren)
                {
                    if (abierto is FrmRefacciones)
                    {
                        abierto.Activate();
                        return;
                    }

                    abierto.Close();
                }

                FrmRefacciones formulario = new FrmRefacciones(negocio);
                formulario.MdiParent = this;
                formulario.Show();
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

        //Evento para abrir el módulo y activar su ventana si ya está abierta.
        private void categoriasMenu_Click(object sender, EventArgs e)
        {
            try
            {
                negocio.ValidarPermiso("Almacen");
                foreach (Form abierto in MdiChildren)
                {
                    if (abierto is FrmCategorias)
                    {
                        abierto.Activate();
                        return;
                    }

                    abierto.Close();
                }

                FrmCategorias formulario = new FrmCategorias(negocio);
                formulario.MdiParent = this;
                formulario.Show();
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

        //Evento para abrir el módulo y activar su ventana si ya está abierta.
        private void reportesMenu_Click(object sender, EventArgs e)
        {
            try
            {
                negocio.ValidarPermiso("Recepcion,Almacen");
                foreach (Form abierto in MdiChildren)
                {
                    if (abierto is FrmReportes)
                    {
                        abierto.Activate();
                        return;
                    }

                    abierto.Close();
                }

                FrmReportes formulario = new FrmReportes(negocio);
                formulario.MdiParent = this;
                formulario.Show();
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

        //Evento para abrir el módulo y activar su ventana si ya está abierta.
        private void trabajoMenu_Click(object sender, EventArgs e)
        {
            try
            {
                negocio.ValidarPermiso("Mecanico");
                foreach (Form abierto in MdiChildren)
                {
                    if (abierto is FrmTrabajoMecanico)
                    {
                        abierto.Activate();
                        return;
                    }

                    abierto.Close();
                }

                FrmTrabajoMecanico formulario = new FrmTrabajoMecanico(negocio);
                formulario.MdiParent = this;
                formulario.Show();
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

        //Evento para abrir la captura de una cuenta nueva con los permisos del administrador.
        private void crearUsuarioMenu_Click(object sender, EventArgs e)
        {
            try
            {
                negocio.ValidarPermiso("Administrador");
                foreach (Form abierto in MdiChildren)
                {
                    if (abierto is FrmCrearUsuario)
                    {
                        abierto.Activate();
                        return;
                    }

                    abierto.Close();
                }

                FrmCrearUsuario formulario = new FrmCrearUsuario(negocio);
                formulario.MdiParent = this;
                formulario.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //Evento para cerrar la sesión y volver a la ventana de acceso.
        private void sesionMenu_Click(object sender, EventArgs e)
        {
            new SeguridadServicio().CerrarSesion(negocio.UsuarioActual);
            CambiarUsuario = true;
            Close();
        }
    }
}
