
using Datos;
using MotoFixLUZ;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace SIGMAF.Desktop
{
    public partial class MenuForm : Form
    { 
        private Dictionary<FontStyle, Font> fuentes;
        public MenuForm()
        {
            InitializeComponent();
            var fondo = MotoFixLUZ.Properties.Resources.fondopantalla;
            foreach (MdiClient mdiClient in Controls.OfType<MdiClient>())
            {
                mdiClient.Dock = DockStyle.Fill;
                mdiClient.BackgroundImage = null;
                mdiClient.BackgroundImageLayout = ImageLayout.Stretch;
                mdiClient.Paint += (_, e) =>
                    e.Graphics.DrawImage(fondo, mdiClient.ClientRectangle);
                mdiClient.Resize += (_, _) => mdiClient.Invalidate();
            }
            btnRegistroMotos.Click += (_, _) => AbrirCatalogosMotos();
            btnRegistrarAtencion.Click += (_, _) => AbrirRegistrarAtencion();
            btnVerHistorial.Click += (_, _) => AbrirHistorialAtenciones();
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {
            inicioToolStripMenuItem_Click(null,null);
        }


        #region MENU STRIP MOTO
        private void inicioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Text = "MOTOFIX LUZ – Menu";
            flowMenu.SuspendLayout();
            flowMenu.Controls.Clear();
            flowMenu.Controls.Add(btnRegistroMotos);
            flowMenu.Controls.Add(btnRegistrarAtencion);
            flowMenu.Controls.Add(btnVerHistorial);

            flowMenu.ResumeLayout();
        }
        #endregion

        #region FORMULARIOS MOTOS

        
        private void AbrirCatalogosServicios()
        {
            if (!Global.AbrirFormulario)
            {
                Global.AbrirFormulario = true;
                this.Text = "MOTOFIX LUZ – Catálogos servicios MOTOS";
                CatalogoServiciosForm frm = new CatalogoServiciosForm();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }
        }
        private void AbrirCatalogosMotos()
        {
            if (!Global.AbrirFormulario)
            {
                Global.AbrirFormulario = true;
                this.Text = "MOTOFIX LUZ – Catálogos MOTOS";
                RegistrarMotoForm frm = new RegistrarMotoForm();
                frm.MdiParent = this;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }
        }

        private void AbrirIngresoAlTaller()
        {
            if (!Global.AbrirFormulario)
            {
                this.Text = "MOTOFIX LUZ – Ingreso de moto al taller";
                IngresoTallerForm frm = new IngresoTallerForm();
                frm.MdiParent = this;
                Global.AbrirFormulario = true;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }            
        }

        private void AbrirHistorialIngresoAlTaller()
        {
            if (!Global.AbrirFormulario)
            {
                this.Text = "MOTOFIX LUZ – Historial de ingreso al taller";
                HistorialServicioForm frm = new HistorialServicioForm();
                frm.MdiParent = this;
                Global.AbrirFormulario = true;
                frm.WindowState = FormWindowState.Maximized;
                frm.Show();
            }            
        }
        private void AbrirRegistrarAtencion()
        {
            if (Global.AbrirFormulario) return;
            Global.AbrirFormulario = true;
            var form = new FrmRegistrarAtencionMoto { MdiParent = this, WindowState = FormWindowState.Maximized };
            form.FormClosed += (_, _) => Global.AbrirFormulario = false;
            form.Show();
        }

        private void AbrirHistorialAtenciones()
        {
            if (Global.AbrirFormulario) return;
            Global.AbrirFormulario = true;
            var form = new FrmHistorialAtencionesMoto { MdiParent = this, WindowState = FormWindowState.Maximized };
            form.Show();
        }
        #endregion


        private void movimientosVentasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            flowMenu.SuspendLayout();
            flowMenu.Controls.Clear();
            flowMenu.ResumeLayout();
        }

       
    }
}
