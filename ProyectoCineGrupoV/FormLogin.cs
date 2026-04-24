using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace ProyectoCineGrupoV
{
    public partial class FormLogin : Form
    {
        private string cadenaConexion = "Data Source=peliculas.db;Version=3;";
        private List<ProyectoCineGrupoV.Models.Pelicula> listaPeliculas = new List<ProyectoCineGrupoV.Models.Pelicula>();

        public FormLogin()
        {
            InitializeComponent();
            InicializarBaseDeDatosUsuarios();
        }

        private void InicializarBaseDeDatosUsuarios()
        {
            if (!File.Exists("peliculas.db"))
            {
                SQLiteConnection.CreateFile("peliculas.db");
            }

            using (SQLiteConnection conexion = new SQLiteConnection(cadenaConexion))
            {
                conexion.Open();
                string query = @"CREATE TABLE IF NOT EXISTS Usuarios (
                                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    Usuario TEXT NOT NULL,
                                    Clave TEXT NOT NULL
                                )";
                using (SQLiteCommand comando = new SQLiteCommand(query, conexion))
                {
                    comando.ExecuteNonQuery();
                }

                string checkQuery = "SELECT COUNT(*) FROM Usuarios";
                using (SQLiteCommand checkCmd = new SQLiteCommand(checkQuery, conexion))
                {
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count == 0)
                    {
                        // NUEVO Usuario por defecto: GrupoV | Clave: 1234
                        string insertQuery = "INSERT INTO Usuarios (Usuario, Clave) VALUES ('GrupoV', '1234')";
                        using (SQLiteCommand insertCmd = new SQLiteCommand(insertQuery, conexion))
                        {
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        private void btnEntrar_Click_1(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text.Trim();

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
            {
                MessageBox.Show("Por favor, ingresa tu usuario y contraseña.");
                return;
            }

            try
            {
                using (SQLiteConnection conexion = new SQLiteConnection(cadenaConexion))
                {
                    conexion.Open();
                    string query = "SELECT COUNT(*) FROM Usuarios WHERE Usuario = @Usuario AND Clave = @Clave";
                    using (SQLiteCommand comando = new SQLiteCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@Usuario", usuario);
                        comando.Parameters.AddWithValue("@Clave", clave);

                        int existe = Convert.ToInt32(comando.ExecuteScalar());

                        if (existe > 0)
                        {
                            MessageBox.Show("¡Bienvenido al sistema!");
                            Form1 menuPrincipal = new Form1();
                            menuPrincipal.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Usuario o contraseña incorrectos.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la base de datos: " + ex.Message);
            }
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }
    }
}
