using System;
using System.Drawing;
using System.Windows.Forms;
using DiseñadorCasas2D.Domain.Entities;
using DiseñadorCasas2D.Infrastructure.Repositories;

namespace DiseñadorCasas2D.Presentation
{
    public partial class Form1 : Form
    {
        private Label labelInfo;
        private Button buttonAgregar;
        private Panel panelPlano;

        private Casa miCasa;
        private HabitacionRepository habRepo;

        public Form1()
        {
            InitializeComponentManual();

            miCasa = new Casa(1, "Mi Casa");
            habRepo = new HabitacionRepository();
        }

        private void InitializeComponentManual()
        {
            this.labelInfo = new Label();
            this.buttonAgregar = new Button();
            this.panelPlano = new Panel();

            // labelInfo
            this.labelInfo.Location = new Point(20, 20);
            this.labelInfo.Size = new Size(300, 30);
            this.labelInfo.Text = "Área total: 0 m²";

            // buttonAgregar
            this.buttonAgregar.Location = new Point(20, 60);
            this.buttonAgregar.Size = new Size(150, 30);
            this.buttonAgregar.Text = "Agregar Habitación";
            this.buttonAgregar.Click += buttonAgregar_Click;

            // panelPlano
            this.panelPlano.Location = new Point(20, 100);
            this.panelPlano.Size = new Size(400, 300);
            this.panelPlano.BorderStyle = BorderStyle.FixedSingle;
            this.panelPlano.BackColor = Color.LightGray;

            // Form
            this.ClientSize = new Size(450, 420);
            this.Controls.Add(this.labelInfo);
            this.Controls.Add(this.buttonAgregar);
            this.Controls.Add(this.panelPlano);
            this.Text = "Diseñador de Casas 2D";
        }

        private void buttonAgregar_Click(object sender, EventArgs e)
        {
            Habitacion nueva = new Habitacion(miCasa.Habitaciones.Count + 1,
                                              $"Hab {miCasa.Habitaciones.Count + 1}",
                                              60, 40);

            miCasa.Habitaciones.Add(nueva);
            habRepo.AgregarHabitacion(nueva);

            // Panel de habitación
            Panel panelHab = new Panel();
            panelHab.Size = new Size((int)nueva.Ancho, (int)nueva.Largo);
            panelHab.BackColor = Color.AliceBlue;
            panelHab.BorderStyle = BorderStyle.FixedSingle;
            panelHab.Tag = nueva;

            // Posición inicial
            panelHab.Location = new Point(10 + miCasa.Habitaciones.Count * 10, 10 + miCasa.Habitaciones.Count * 10);

            // Label interno para nombre y tamaño
            Label lbl = new Label();
            lbl.Text = $"{nueva.Nombre} ({nueva.Ancho}x{nueva.Largo})";
            lbl.Dock = DockStyle.Fill;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.BackColor = Color.Transparent;
            panelHab.Controls.Add(lbl);

            // Eventos para arrastrar
            panelHab.MouseDown += PanelHab_MouseDown;
            panelHab.MouseMove += PanelHab_MouseMove;
            panelHab.MouseUp += PanelHab_MouseUp;

            // Evento click derecho para eliminar
            panelHab.MouseClick += PanelHab_MouseClick;

            panelPlano.Controls.Add(panelHab);

            ActualizarAreaTotal();
        }

        // Variables para arrastrar
        private bool arrastrando = false;
        private Point offset;

        private void PanelHab_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                arrastrando = true;
                offset = e.Location;
            }
        }

        private void PanelHab_MouseMove(object sender, MouseEventArgs e)
        {
            if (arrastrando)
            {
                Panel panel = sender as Panel;
                panel.Location = panelPlano.PointToClient(MousePosition - new Size(offset));
            }
        }

        private void PanelHab_MouseUp(object sender, MouseEventArgs e)
        {
            arrastrando = false;
        }

        private void PanelHab_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                Panel panel = sender as Panel;
                Habitacion hab = panel.Tag as Habitacion;

                // Eliminar habitación
                miCasa.Habitaciones.Remove(hab);
                habRepo.ObtenerTodas().Remove(hab);
                panelPlano.Controls.Remove(panel);

                ActualizarAreaTotal();
            }
        }

        private void ActualizarAreaTotal()
        {
            labelInfo.Text = $"Área total: {miCasa.CalcularAreaTotal()} m²";
        }
    }
}
