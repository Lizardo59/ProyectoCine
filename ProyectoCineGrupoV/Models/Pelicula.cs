using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace ProyectoCineGrupoV.Models
{
 
    public class Pelicula
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public decimal Precio { get; set; }
        public string Cine { get; set; }
        public string Horario { get; set; }

        [JsonPropertyName("Duracion")]
        public string PeliAnimada { get; set; }

        [JsonPropertyName("Genero")]
        public string Cineanimado { get; set; }
    }
}
