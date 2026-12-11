namespace Proyecto_4_parcial
{
    partial class Form1
    {
        private MenuStrip menuPrincipal;
        private ToolStripMenuItem clientesMenu;
        private ToolStripMenuItem vehiculosMenu;
        private ToolStripMenuItem serviciosMenu;
        private ToolStripMenuItem mecanicosMenu;
        private ToolStripMenuItem ordenesMenu;
        private ToolStripMenuItem capturarOrdenMenu;
        private ToolStripMenuItem consultarOrdenesMenu;
        private ToolStripMenuItem inventarioMenu;
        private ToolStripMenuItem refaccionesMenu;
        private ToolStripMenuItem categoriasMenu;
        private ToolStripMenuItem reportesMenu;
        private ToolStripMenuItem trabajoMenu;
        private ToolStripMenuItem crearUsuarioMenu;
        private ToolStripMenuItem sesionMenu;
        private void InitializeComponent()
        {
            menuPrincipal = new MenuStrip();
            clientesMenu = new ToolStripMenuItem();
            vehiculosMenu = new ToolStripMenuItem();
            serviciosMenu = new ToolStripMenuItem();
            mecanicosMenu = new ToolStripMenuItem();
            ordenesMenu = new ToolStripMenuItem();
            capturarOrdenMenu = new ToolStripMenuItem();
            consultarOrdenesMenu = new ToolStripMenuItem();
            inventarioMenu = new ToolStripMenuItem();
            refaccionesMenu = new ToolStripMenuItem();
            categoriasMenu = new ToolStripMenuItem();
            reportesMenu = new ToolStripMenuItem();
            trabajoMenu = new ToolStripMenuItem();
            crearUsuarioMenu = new ToolStripMenuItem();
            sesionMenu = new ToolStripMenuItem();
            menuPrincipal.SuspendLayout();
            SuspendLayout();
            // 
            // menuPrincipal
            // 
            menuPrincipal.ImageScalingSize = new Size(20, 20);
            menuPrincipal.Items.AddRange(new ToolStripItem[] { clientesMenu, vehiculosMenu, serviciosMenu, mecanicosMenu, ordenesMenu, inventarioMenu, reportesMenu, trabajoMenu, crearUsuarioMenu, sesionMenu });
            menuPrincipal.Location = new Point(0, 0);
            menuPrincipal.Name = "menuPrincipal";
            menuPrincipal.Size = new Size(1200, 28);
            menuPrincipal.TabIndex = 1;
            // 
            // clientesMenu
            // 
            clientesMenu.Name = "clientesMenu";
            clientesMenu.Size = new Size(75, 24);
            clientesMenu.Text = "1. Clientes";
            clientesMenu.Click += clientesMenu_Click;
            // 
            // vehiculosMenu
            // 
            vehiculosMenu.Name = "vehiculosMenu";
            vehiculosMenu.Size = new Size(85, 24);
            vehiculosMenu.Text = "2. Vehículos";
            vehiculosMenu.Click += vehiculosMenu_Click;
            // 
            serviciosMenu.Name = "serviciosMenu";
            serviciosMenu.Text = "3. Servicios";
            serviciosMenu.Click += serviciosMenu_Click;
            mecanicosMenu.Name = "mecanicosMenu";
            mecanicosMenu.Text = "4. Mecánicos";
            mecanicosMenu.Click += mecanicosMenu_Click;
            ordenesMenu.Name = "ordenesMenu";
            ordenesMenu.Text = "5. Órdenes de servicio";
            ordenesMenu.DropDownItems.AddRange(new ToolStripItem[] { capturarOrdenMenu, consultarOrdenesMenu });
            capturarOrdenMenu.Name = "capturarOrdenMenu";
            capturarOrdenMenu.Text = "5.1 Capturar orden";
            capturarOrdenMenu.Click += capturarOrdenMenu_Click;
            consultarOrdenesMenu.Name = "consultarOrdenesMenu";
            consultarOrdenesMenu.Text = "5.2 Consultar y dar seguimiento";
            consultarOrdenesMenu.Click += consultarOrdenesMenu_Click;
            inventarioMenu.Name = "inventarioMenu";
            inventarioMenu.Text = "6. Inventario";
            refaccionesMenu.Name = "refaccionesMenu";
            refaccionesMenu.Text = "6.1 Refacciones";
            refaccionesMenu.Click += refaccionesMenu_Click;
            categoriasMenu.Name = "categoriasMenu";
            categoriasMenu.Text = "6.2 Categorías";
            categoriasMenu.Click += categoriasMenu_Click;
            reportesMenu.Name = "reportesMenu";
            reportesMenu.Text = "7. Consultas y reportes";
            reportesMenu.Click += reportesMenu_Click;
            trabajoMenu.Name = "trabajoMenu";
            trabajoMenu.Text = "8. Mi trabajo";
            trabajoMenu.Click += trabajoMenu_Click;
            crearUsuarioMenu.Name = "crearUsuarioMenu";
            crearUsuarioMenu.Text = "9. Crear usuario";
            crearUsuarioMenu.Visible = false;
            crearUsuarioMenu.Click += crearUsuarioMenu_Click;
            sesionMenu.Name = "sesionMenu";
            sesionMenu.Text = "Cerrar sesión";
            sesionMenu.Click += sesionMenu_Click;
            inventarioMenu.DropDownItems.AddRange(new ToolStripItem[] { refaccionesMenu, categoriasMenu });
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 750);
            Controls.Add(menuPrincipal);
            Font = new Font("Segoe UI", 10F);
            IsMdiContainer = true;
            MainMenuStrip = menuPrincipal;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Taller mecánico ";
            WindowState = FormWindowState.Maximized;
            menuPrincipal.ResumeLayout(false);
            menuPrincipal.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
