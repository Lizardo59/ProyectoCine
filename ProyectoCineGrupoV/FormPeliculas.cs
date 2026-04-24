using ProyectoCineGrupoV.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ProyectoCineGrupoV
{
    public partial class FormPeliculas : Form
    {
        // La base de datos será un archivo llamado "peliculas.db" en tu carpeta bin/Debug
        private string cadenaConexion = "Data Source=peliculas.db;Version=3;";
        private List<Pelicula> listaPeliculas = new List<Pelicula>();

        public FormPeliculas()
        {
            InitializeComponent();
        }

        public FormPeliculas(List<Pelicula> peliculas)
        {
            InitializeComponent();
            this.listaPeliculas = peliculas;
        }

        private void FormPeliculas_Load(object sender, EventArgs e)
        {
            InicializarBaseDeDatos(); // Crea el archivo y la tabla si no existen
            CargarDatos();
        }

        // --- MÉTODO PARA CREAR LA BASE DE DATOS LOCAL AUTOMÁTICAMENTE ---
        private void InicializarBaseDeDatos()
        {
            if (!File.Exists("peliculas.db"))
            {
                SQLiteConnection.CreateFile("peliculas.db");
            }

            using (SQLiteConnection conexion = new SQLiteConnection(cadenaConexion))
            {
                conexion.Open();
                string query = @"CREATE TABLE IF NOT EXISTS Peliculas (
                                    Id INTEGER PRIMARY KEY,
                                    Titulo TEXT NOT NULL,
                                    PeliAnimada TEXT,
                                    Cineanimado TEXT,
                                    Precio REAL,
                                    Cine TEXT,
                                    Horario TEXT
                                )";
                using (SQLiteCommand comando = new SQLiteCommand(query, conexion))
                {
                    comando.ExecuteNonQuery();
                }
            }
        }

        private void MostrarDatos()
        {
            dgvPeliculas.DataSource = null;
            if (listaPeliculas.Count > 0)
                dgvPeliculas.DataSource = listaPeliculas;
        }

        private void CargarDatos()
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
                MostrarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message);
            }
        }

        // --- BOTÓN AGREGAR ---
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtId.Text);

                if (listaPeliculas.Any(peli => peli.Id == id))
                {
                    MessageBox.Show("El ID ya existe.");
                    return;
                }

                // NUEVO: Validamos que NO se repita el mismo título de película
                if (listaPeliculas.Any(peli => peli.Titulo != null && peli.Titulo.Equals(txttitulo.Text, StringComparison.OrdinalIgnoreCase)))
                {
                    MessageBox.Show("¡Esta película ya está registrada! No puedes duplicar los mismos datos.");
                    return;
                }

                using (SQLiteConnection conexion = new SQLiteConnection(cadenaConexion))
                {
                    conexion.Open();
                    string query = "INSERT INTO Peliculas (Id, Titulo, PeliAnimada, Cineanimado, Precio, Cine, Horario) " +
                                   "VALUES (@Id, @Titulo, @PeliAnimada, @Cineanimado, @Precio, @Cine, @Horario)";
                    using (SQLiteCommand comando = new SQLiteCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@Id", id);
                        comando.Parameters.AddWithValue("@Titulo", txttitulo.Text);
                        comando.Parameters.AddWithValue("@PeliAnimada", txtpelianimada.Text);
                        comando.Parameters.AddWithValue("@Cineanimado", txtcineanimado.Text);
                        comando.Parameters.AddWithValue("@Precio", decimal.Parse(txtPrecio.Text));
                        comando.Parameters.AddWithValue("@Cine", txtCine.Text);
                        comando.Parameters.AddWithValue("@Horario", txtHorario.Text);

                        comando.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Película agregada correctamente.");
                CargarDatos();
                button5_Click(sender, e); // NUEVO: Limpiamos las casillas automáticamente
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar: " + ex.Message);
            }
        }

        // --- BOTÓN EDITAR ---
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtId.Text);

                if (string.IsNullOrWhiteSpace(txttitulo.Text)) { MessageBox.Show("El título no puede estar vacío."); return; }
                if (string.IsNullOrWhiteSpace(txtpelianimada.Text)) { MessageBox.Show("La película Animada no puede estar vacía."); return; }
                if (string.IsNullOrWhiteSpace(txtcineanimado.Text)) { MessageBox.Show("El Cine Animado no puede estar vacío."); return; }
                if (string.IsNullOrWhiteSpace(txtPrecio.Text) || !decimal.TryParse(txtPrecio.Text, out _)) { MessageBox.Show("El precio debe ser un número decimal válido."); return; }

                DialogResult result = MessageBox.Show("¿Desea editar esta película?", "Confirmar", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    using (SQLiteConnection conexion = new SQLiteConnection(cadenaConexion))
                    {
                        conexion.Open();
                        string query = "UPDATE Peliculas SET Titulo=@Titulo, PeliAnimada=@PeliAnimada, Cineanimado=@Cineanimado, " +
                                       "Precio=@Precio, Cine=@Cine, Horario=@Horario WHERE Id=@Id";
                        using (SQLiteCommand comando = new SQLiteCommand(query, conexion))
                        {
                            comando.Parameters.AddWithValue("@Id", id);
                            comando.Parameters.AddWithValue("@Titulo", txttitulo.Text);
                            comando.Parameters.AddWithValue("@PeliAnimada", txtpelianimada.Text);
                            comando.Parameters.AddWithValue("@Cineanimado", txtcineanimado.Text);
                            comando.Parameters.AddWithValue("@Precio", decimal.Parse(txtPrecio.Text));
                            comando.Parameters.AddWithValue("@Cine", txtCine.Text);
                            comando.Parameters.AddWithValue("@Horario", txtHorario.Text);

                            int filasAfectadas = comando.ExecuteNonQuery();
                            if (filasAfectadas > 0)
                            {
                                MessageBox.Show("Película actualizada correctamente.");
                                CargarDatos();
                            }
                            else
                            {
                                MessageBox.Show("Película no encontrada en la base de datos.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar: " + ex.Message);
            }
        }

        // --- BOTÓN ELIMINAR ---
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(txtId.Text);

                DialogResult result = MessageBox.Show("¿Desea eliminar esta película?", "Confirmar", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    using (SQLiteConnection conexion = new SQLiteConnection(cadenaConexion))
                    {
                        conexion.Open();
                        string query = "DELETE FROM Peliculas WHERE Id=@Id";
                        using (SQLiteCommand comando = new SQLiteCommand(query, conexion))
                        {
                            comando.Parameters.AddWithValue("@Id", id);
                            int filasAfectadas = comando.ExecuteNonQuery();

                            if (filasAfectadas > 0)
                            {
                                MessageBox.Show("Película eliminada correctamente.");
                                CargarDatos();
                                button5_Click(sender, e); // Limpiamos los TextBox
                            }
                            else
                            {
                                MessageBox.Show("Película no encontrada.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        // --- BOTÓN BUSCAR ---
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                Pelicula peli = null;

                if (!string.IsNullOrWhiteSpace(txtId.Text))
                    peli = listaPeliculas.FirstOrDefault(p => p.Id == int.Parse(txtId.Text));
                else if (!string.IsNullOrWhiteSpace(txttitulo.Text))
                    peli = listaPeliculas.FirstOrDefault(p => p.Titulo != null && p.Titulo.Equals(txttitulo.Text, StringComparison.OrdinalIgnoreCase));
                else if (!string.IsNullOrWhiteSpace(txtpelianimada.Text))
                    peli = listaPeliculas.FirstOrDefault(p => p.PeliAnimada != null && p.PeliAnimada.Equals(txtpelianimada.Text, StringComparison.OrdinalIgnoreCase));
                else if (!string.IsNullOrWhiteSpace(txtcineanimado.Text))
                    peli = listaPeliculas.FirstOrDefault(p => p.Cineanimado != null && p.Cineanimado.Equals(txtcineanimado.Text, StringComparison.OrdinalIgnoreCase));
                else if (!string.IsNullOrWhiteSpace(txtPrecio.Text))
                    peli = listaPeliculas.FirstOrDefault(p => p.Precio == decimal.Parse(txtPrecio.Text));
                else if (!string.IsNullOrWhiteSpace(txtCine.Text))
                    peli = listaPeliculas.FirstOrDefault(p => p.Cine != null && p.Cine.Equals(txtCine.Text, StringComparison.OrdinalIgnoreCase));
                else if (!string.IsNullOrWhiteSpace(txtHorario.Text))
                    peli = listaPeliculas.FirstOrDefault(p => p.Horario != null && p.Horario.Equals(txtHorario.Text, StringComparison.OrdinalIgnoreCase));

                if (peli != null)
                {
                    txtId.Text = peli.Id.ToString();
                    txttitulo.Text = peli.Titulo;
                    txtpelianimada.Text = peli.PeliAnimada;
                    txtcineanimado.Text = peli.Cineanimado;
                    txtPrecio.Text = peli.Precio.ToString();
                    txtCine.Text = peli.Cine;
                    txtHorario.Text = peli.Horario;
                }
                else
                {
                    MessageBox.Show("No hay registro de esta película.");
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Información no válida.");
            }
        }

        // --- BOTÓN LIMPIAR ---
        private void button5_Click(object sender, EventArgs e)
        {
            txtId.Clear();
            txttitulo.Clear();
            txtcineanimado.Clear();
            txtpelianimada.Clear();
            txtPrecio.Clear();
            txtCine.Clear();
            txtHorario.Clear();
        }

        // --- EVENTO DATAGRIDVIEW ---
        private void dgvPeliculas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvPeliculas.Rows[e.RowIndex];
                txtId.Text = fila.Cells["Id"].Value.ToString();
                txttitulo.Text = fila.Cells["Titulo"].Value.ToString();
                txtpelianimada.Text = fila.Cells["PeliAnimada"].Value.ToString();
                txtcineanimado.Text = fila.Cells["Cineanimado"].Value.ToString();
                txtPrecio.Text = fila.Cells["Precio"].Value.ToString();
                txtCine.Text = fila.Cells["Cine"].Value.ToString();
                txtHorario.Text = fila.Cells["Horario"].Value.ToString();
            }
        }

        // Métodos de la interfaz y traducciones
        private void idiomaToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void esToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Text = "Películas";
            label1.Text = "Id";
            label2.Text = "Título";
            label3.Text = "Película";
            label4.Text = "Cine";
            label5.Text = "Precio";
            btnAgregar.Text = "Agregar";
            btnBuscar.Text = "Buscar";
            btnEditar.Text = "Editar";
            btnEliminar.Text = "Eliminar";
            btnLimpiar.Text = "Limpiar";
            label6.Text = "Cine";
            label7.Text = "Horario";
            label8.Text = "Animada";
            label9.Text = "Animado";
        }

        private void enToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Text = "Movies";
            label1.Text = "Id";
            label2.Text = "Title";
            label3.Text = "Movie";
            label4.Text = "Cinema";
            label5.Text = "Price";
            btnAgregar.Text = "Add";
            btnBuscar.Text = "Search";
            btnEditar.Text = "Edit";
            btnEliminar.Text = "Delete";
            btnLimpiar.Text = "Clear";
            label6.Text = "Cinema";
            label7.Text = "Schedule";
            label8.Text = "Animated";
            label9.Text = "Animated";
        }

        private void consultasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormConsultas frm = new FormConsultas(listaPeliculas);
            frm.Show();
        }

        // Eventos vacíos que pedía el diseñador para no dar error
        private void txtPrecio_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtGenero_TextChanged(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}


