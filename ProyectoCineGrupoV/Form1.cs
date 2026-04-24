using ProyectoCineGrupoV.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ProyectoCineGrupoV
{
    public partial class Form1 : Form
    {
        // Mantenemos esta lista para que los constructores de tus otras ventanas 
        // no den error, aunque ahora ellas mismas leen de la base de datos.
        private List<Pelicula> listaPeliculas = new List<Pelicula>();

        public Form1()
        {
            InitializeComponent();
        }

        private void películasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Al abrir la ventana, ella solita se conecta a SQLite
            FormPeliculas frm = new FormPeliculas(listaPeliculas);
            frm.ShowDialog(); // Modal, no permite interactuar con otras cosas fuera de su ventana hasta que se cierre.
        }

        private void consultasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Al abrir las consultas, también trae los datos fresquitos de la base
            FormConsultas frm = new FormConsultas(listaPeliculas);
            frm.Show(); // No modal, permite interactuar con otras cosas fuera de su ventana.
        }

        private void esToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            menuStrip1.Items[0].Text = "Películas";
            idiomaToolStripMenuItem1.Text = "Idioma";
        }

        private void enToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            menuStrip1.Items[0].Text = "Movies";
            idiomaToolStripMenuItem1.Text = "Language";
        }

        // --- Eventos vacíos de la interfaz ---
        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void idiomaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
        }
    }
}