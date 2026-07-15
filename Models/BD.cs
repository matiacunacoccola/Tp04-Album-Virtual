using Dapper;
using Microsoft.Data.SqlClient;

namespace TPFinal.Models
{
    public class BD
    {
        private string _connectionString =
            @"Server=localhost; Database= album; Integrated Security= True; TrustServerCertificate=True;";

        public List<Jugador> ObtenerJugadores()
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Jugador";
                List<Jugador> lista = connection.Query<Jugador>(query).ToList();
                return lista;
            }
        }
        public List<Seleccion> ObtenerSelecciones()
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Seleccion";
                List<Seleccion> lista = connection.Query<Seleccion>(query).ToList();
                return lista;
            }
        }
        public List<Figurita> ObtenerFiguritas()
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query= "SELECT * FROM Figuritas";
                List<Figurita> lista = connection.Query<Figurita>(query).ToList();
                return lista;
            }
        }
        public Figurita ObtenerFiguritaPorJugador(int idJugador)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Figuritas WHERE idJugador = @pIdJugador";
                Figurita figurita = connection.QueryFirstOrDefault<Figurita>(query, new {pIdJugador=idJugador});
                return figurita;
            }
        }
        public void InsertarFigurita(int idJugador)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query= "INSERT INTO Figuritas (cantidad, pegada, idJugador) VALUES (1, 0, @pIdJugador)";
                connection.Execute(query, new {pIdJugador=idJugador});
            }
        }
        public void IncrementarCantidad(int idJugador)
        {
            using (SqlConnection connection= new SqlConnection(_connectionString))
            {
                string query= "UPDATE Figuritas SET cantidad = cantidad + 1 WHERE idJugador = @pIdJugador";
                connection.Execute(query, new {pIdJugador=idJugador});
            }
        }
        public void MarcarPegada(int idJugador)
        {
            using (SqlConnection connection= new SqlConnection(_connectionString))
            {
                string query= "UPDATE Figuritas SET pegada = 1 WHERE idJugador = @pIdJugador";
                connection.Execute(query, new {pIdJugador=idJugador});
            }
        }
    }
}