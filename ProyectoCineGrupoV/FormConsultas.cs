using ProyectoCineGrupoV.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite; // Necesario para nuestra base de datos local
using System.Linq;
using System.Windows.Forms;

namespace ProyectoCineGrupoV
{
    public partial class FormConsultas : Form
    {
        // Ruta a nuestra base de datos local
        private string cadenaConexion = "Data Source=peliculas.db;Version=3;";
        private List<Pelicula> listaPeliculas = new List<Pelicula>();

        public FormConsultas(List<Pelicula> peliculas)
        {
            InitializeComponent();

            // Leemos los datos directamente de la base de datos para que estén súper actualizados
            CargarDatosDesdeBD();
            CargarCombos();
        }

        // --- NUEVO: MÉTODO PARA TRAER DATOS FRESCOS ---
        private void CargarDatosDesdeBD()
        {
            listaPeliculas.Clear();
            try
            {
                using (SQLiteConnection conexion = new SQLiteConnection(cadenaConexion))
                {
                    conexion.Open();
                    string query = "SELECT Id, Titulo, PeliAnimada, Cineanimado, Precio, Cine, Horario FROM Peliculas";
                    using (SQLiteCommand comando = new SQLiteCommand(query, conexion))
                    {
                        using (SQLiteDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Pelicula peli = new Pelicula
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    Titulo = reader["Titulo"].ToString(),
                                    PeliAnimada = reader["PeliAnimada"].ToString(),
                                    Cineanimado = reader["Cineanimado"].ToString(),
                                    Precio = Convert.ToDecimal(reader["Precio"]),
                                    Cine = reader["Cine"].ToString(),
                                    Horario = reader["Horario"].ToString()
                                };
                                listaPeliculas.Add(peli);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar consultas: " + ex.Message);
            }
        }

        private void CargarCombos()
        {
            // Filtramos los nulos para evitar errores si dejaste algún campo vacío al guardar
            comboBox1.DataSource = listaPeliculas.Where(p => p.Titulo != null).Select(p => p.Titulo).Distinct().ToList();
            comboBox2.DataSource = listaPeliculas.Where(p => p.Cine != null).Select(p => p.Cine).Distinct().ToList();
            comboBox3.DataSource = listaPeliculas.Where(p => p.Horario != null).Select(p => p.Horario).Distinct().ToList();
            comboBox4.DataSource = listaPeliculas.Where(p => p.PeliAnimada != null).Select(p => p.PeliAnimada).Distinct().ToList();
            comboBox5.DataSource = listaPeliculas.Where(p => p.Cineanimado != null).Select(p => p.Cineanimado).Distinct().ToList();
            comboBox6.DataSource = listaPeliculas.Select(p => p.Precio.ToString()).Distinct().ToList();

            // Esto hace que los combos arranquen en blanco en vez de auto-seleccionar la primera opción
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            comboBox4.SelectedIndex = -1;
            comboBox5.SelectedIndex = -1;
            comboBox6.SelectedIndex = -1;
        }

        private void FormConsultas_Load(object sender, EventArgs e)
        {
            dgvConsultas.Columns.Clear();
            dgvConsultas.AutoGenerateColumns = false;

            dgvConsultas.Columns.Add("Titulo", "Título");
            dgvConsultas.Columns.Add("Cine", "Cine");
            dgvConsultas.Columns.Add("Horario", "Horario");
            dgvConsultas.Columns.Add("Precio", "Precio");
            dgvConsultas.Columns.Add("PeliAnimada", "Película Animada");
            dgvConsultas.Columns.Add("Cineanimado", "Cine Animado");
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            // Limpiamos la tabla para que no se acumulen las búsquedas anteriores
            dgvConsultas.Rows.Clear();

            var filtradas = listaPeliculas.Where(p =>
               (string.IsNullOrEmpty(comboBox1.Text) || p.Titulo == comboBox1.Text) &&
               (string.IsNullOrEmpty(comboBox2.Text) || p.Cine == comboBox2.Text) &&
               (string.IsNullOrEmpty(comboBox3.Text) || p.Horario == comboBox3.Text) &&
               (string.IsNullOrEmpty(comboBox4.Text) || p.PeliAnimada == comboBox4.Text) &&
               (string.IsNullOrEmpty(comboBox5.Text) || p.Cineanimado == comboBox5.Text) &&
               (string.IsNullOrEmpty(comboBox6.Text) || p.Precio.ToString() == comboBox6.Text)
           ).ToList();

            foreach (var peli in filtradas)
            {
                dgvConsultas.Rows.Add(
                    peli.Titulo,
                    peli.Cine,
                    peli.Horario,
                    peli.Precio,
                    peli.PeliAnimada,
                    peli.Cineanimado
                );
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvConsultas.Rows[e.RowIndex];

                // Los signos "?" arreglan los errores amarillos por si una celda está vacía
                comboBox1.Text = fila.Cells["Titulo"].Value?.ToString() ?? "";
                comboBox2.Text = fila.Cells["Cine"].Value?.ToString() ?? "";
                comboBox3.Text = fila.Cells["Horario"].Value?.ToString() ?? "";
                comboBox4.Text = fila.Cells["PeliAnimada"].Value?.ToString() ?? "";
                comboBox5.Text = fila.Cells["Cineanimado"].Value?.ToString() ?? "";
                comboBox6.Text = fila.Cells["Precio"].Value?.ToString() ?? "";
            }
        }

        // Eventos vacíos que pide la interfaz visual
        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}
