using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;


namespace BoardGameCli
{
    internal class Statisztika
    {
        private readonly string connectionString;

        public Statisztika()
        {
            this.connectionString = "Server=localhost;Database=boardgamedb;User Id=root;Pwd='';";
        }

        public List<BoardGame> ImportData()
        {
            var boardgames = new List<BoardGame>();
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    var query = "SELECT * FROM boardgames";
                    using(MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using(MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                BoardGame boardGame = new BoardGame(
                                    reader.GetInt32("id"),
                                    reader.GetString("name"),
                                    reader.GetString("category"),
                                    reader.GetInt32("players")
                                    );
                                boardgames.Add(boardGame);
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Hiba az adatbázis betöltése során: " + ex.Message);
                Environment.Exit(1);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Nem az adatbázis köthető hiba történt: " + ex.Message);
                Environment.Exit(1);
            }
            return boardgames;
        }

        public void AddBoardGame(string name, string category, int playerCount)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                var query = "INSERT INTO boardgames (name, category, players) VALUES (@name, @category, @players)";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", name);
                    command.Parameters.AddWithValue("@category", category);
                    command.Parameters.AddWithValue("@players", playerCount);
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<string> Categories(List<BoardGame> boardgames)
        {
            List<string> categories = boardgames.Select(x => x.Category).ToList();

            return categories;
        }

        
    }
}
