using System;
using System.Data.SQLite;
using System.Windows;

namespace StarkIndustryApp
{
    public partial class TicketCreationWindow : Window
    {
        private long _currentUserId;
        private string _currentUsername;
        private string dbPath = "C:\\Users\\strei\\Desktop\\projet marvel\\Database Marvel\\DatabaseMarvel\\identifier.sqlite";

        public TicketCreationWindow(long userId, string username)
        {
            InitializeComponent();
            _currentUserId = userId;
            _currentUsername = username;
            DateCreationTextBox.Text = DateTime.Now.ToString("yyyy-MM-dd");
            NomTicketTextBox.Text = GenerateTicketNumber();
        }
        private string GenerateTicketNumber()
        {
            Random random = new Random();
            int randomNumber = random.Next(1000, 10000);
            string ticketPrefix = "TICKET-";
            return ticketPrefix + randomNumber.ToString();
        }
        private void Retour_Click(object sender, RoutedEventArgs e)
        {
            MainWindow loginWindow = new MainWindow();
            loginWindow.Show();
            this.Close();
        }
        
        private void VoirMesTickets_Click(object sender, RoutedEventArgs e)
        {
            UserTicketsWindow ticketsWindow = new UserTicketsWindow(_currentUserId);
            ticketsWindow.Show();
        }

        private void SubmitTicket(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
                {
                    connection.Open();

                    string insertQuery = @"
                    INSERT INTO ticket (
                        nom_ticket, demande, date_creation, categorie, service,
                        id_utilisateur, statut, priorite, technicien, nom_utilisateur
                    )
                    VALUES (
                        @nom_ticket, @demande, @date_creation, @categorie, @service,
                        @id_utilisateur, @statut, @priorite, @technicien, @nom_utilisateur
                    );";

                    using (var cmd = new SQLiteCommand(insertQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@nom_ticket", NomTicketTextBox.Text);
                        cmd.Parameters.AddWithValue("@demande", DescriptionTextBox.Text);
                        cmd.Parameters.AddWithValue("@date_creation", DateTime.Now.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@categorie", CategorieComboBox.Text);
                        cmd.Parameters.AddWithValue("@service", ServiceComboBox.Text);
                        cmd.Parameters.AddWithValue("@id_utilisateur", _currentUserId);
                        cmd.Parameters.AddWithValue("@statut", "Nouveau");
                        cmd.Parameters.AddWithValue("@priorite", "Moyenne");
                        cmd.Parameters.AddWithValue("@technicien", "");
                        cmd.Parameters.AddWithValue("@nom_utilisateur", _currentUsername);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Ticket créé avec succès !");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'enregistrement du ticket : {ex.Message}");
            }
            
        }
    }
}
