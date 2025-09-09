using System.Collections.Generic;
using System.Data.SQLite;
using System.Windows;

namespace StarkIndustryApp
{
    public partial class UserTicketsWindow : Window
    {
        private long _userId;
        private string dbPath = "C:\\Users\\strei\\Desktop\\projet marvel\\Database Marvel\\DatabaseMarvel\\identifier.sqlite";

        public UserTicketsWindow(long userId)
        {
            InitializeComponent();
            _userId = userId;
            LoadUserTickets();
        }

        private void LoadUserTickets()
        {
            var tickets = new List<Ticket>();

            using (var connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
            {
                connection.Open();
                string query = @"
SELECT nom_ticket, demande, date_creation, statut, priorite, categorie, service, technicien
FROM ticket
WHERE id_utilisateur = @userId;";

                using (var cmd = new SQLiteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@userId", _userId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tickets.Add(new Ticket
                            {
                                nom_ticket    = reader["nom_ticket"].ToString(),
                                demande       = reader["demande"].ToString(),
                                date_creation = reader["date_creation"].ToString(),
                                statut        = reader["statut"].ToString(),
                                priorite      = reader["priorite"].ToString(),
                                categorie     = reader["categorie"].ToString(),
                                service       = reader["service"].ToString(),
                                technicien    = reader["technicien"].ToString()
                            });
                        }
                    }
                }
            }

            UserTicketsDataGrid.ItemsSource = tickets;
        }

        public class Ticket
        {
            public string nom_ticket { get; set; }
            public string demande { get; set; }
            public string date_creation { get; set; }
            public string statut { get; set; }
            public string priorite { get; set; }
            public string categorie { get; set; }
            public string service { get; set; }
            public string technicien { get; set; }
        }
    }
}
