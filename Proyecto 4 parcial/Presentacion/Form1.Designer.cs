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
            sesionMenu = new ToolStripMenuItem();
            menuPrincipal.SuspendLayout();
            SuspendLayout();
            // 
            // menuPrincipal
            // 
            menuPrincipal.ImageScalingSize = new Size(20, 20);
            menuPrincipal.Items.AddRange(new ToolStripItem[] { clientesMenu, vehiculosMenu, serviciosMenu, mecanicosMenu, ordenesMenu, inventarioMenu, reportesMenu, trabajoMenu, sesionMenu });
            menuPrincipal.Location = new Point(0, 0);
            menuPrincipal.Name = "menuPrincipal";
            menuPrincipal.Size = new Size(1200, 28);
            menuPrincipal.TabIndex = 1;
            // 
            // clientesMenu
            // 
            clientesMenu.Name = "clientesMenu";
            clientesMenu.Size = new Size(75, 24);
            clientesMenu.Text = "Clientes";
            clientesMenu.Click += clientesMenu_Click;
            // 
            // vehiculosMenu
            // 
            vehiculosMenu.Name = "vehiculosMenu";
            vehiculosMenu.Size = new Size(85, 24);
            vehiculosMenu.Text = "Vehículos";
            vehiculosMenu.Click += vehiculosMenu_Click;
            // 
            serviciosMenu.Name = "serviciosMenu";
            serviciosMenu.Text = "Servicios";
            serviciosMenu.Click += serviciosMenu_Click;
            mecanicosMenu.Name = "mecanicosMenu";
            mecanicosMenu.Text = "Mecánicos";
            mecanicosMenu.Click += mecanicosMenu_Click;
            ordenesMenu.Name = "ordenesMenu";
            ordenesMenu.Text = "Órdenes de servicio";
            ordenesMenu.DropDownItems.AddRange(new ToolStripItem[] { capturarOrdenMenu, consultarOrdenesMenu });
            capturarOrdenMenu.Name = "capturarOrdenMenu";
            capturarOrdenMenu.Text = "Capturar orden";
            capturarOrdenMenu.Click += capturarOrdenMenu_Click;
            consultarOrdenesMenu.Name = "consultarOrdenesMenu";
            consultarOrdenesMenu.Text = "Consultar órdenes y seguimiento";
            consultarOrdenesMenu.Click += consultarOrdenesMenu_Click;
            inventarioMenu.Name = "inventarioMenu";
            inventarioMenu.Text = "Inventario";
            refaccionesMenu.Name = "refaccionesMenu";
            refaccionesMenu.Text = "Refacciones e inventario";
            refaccionesMenu.Click += refaccionesMenu_Click;
            categoriasMenu.Name = "categoriasMenu";
            categoriasMenu.Text = "Categorías";
            categoriasMenu.Click += categoriasMenu_Click;
            reportesMenu.Name = "reportesMenu";
            reportesMenu.Text = "Consultas y reportes";
            reportesMenu.Click += reportesMenu_Click;
            trabajoMenu.Name = "trabajoMenu";
            trabajoMenu.Text = "Mi trabajo";
            trabajoMenu.Click += trabajoMenu_Click;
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
