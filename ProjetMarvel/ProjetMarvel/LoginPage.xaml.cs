using System.Windows.Controls;
using System.Windows;
using System.Data.SQLite;

namespace StarkIndustryApp
{
    public partial class LoginPage : Page
    {
        private Frame _frame;
        private string dbPath = "C:\\Users\\strei\\Desktop\\projet marvel\\Database Marvel\\DatabaseMarvel\\identifier.sqlite";

        public LoginPage(Frame frame)
        {
            InitializeComponent();
            _frame = frame;
        }

        private void SubmitLogin(object sender, RoutedEventArgs e)
        {
            string nomUtilisateur = NomTextBox.Text.Trim();
            string motDePasse = MotDePassePasswordBox.Password.Trim();

            if (string.IsNullOrWhiteSpace(nomUtilisateur) || string.IsNullOrWhiteSpace(motDePasse))
            {
                MessageBox.Show("Veuillez remplir tous les champs.");
                return;
            }

            try
            {
                using (var connection = new SQLiteConnection($"Data Source=\"{dbPath}\";Version=3;"))
                {
                    connection.Open();

                    string query = "SELECT id_utilisateur, role FROM utilisateur WHERE nom_utilisateur = @nom AND mot_de_passe = @mot_de_passe";
                    using (var cmd = new SQLiteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@nom", nomUtilisateur);
                        cmd.Parameters.AddWithValue("@mot_de_passe", motDePasse);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                long userId = reader.GetInt64(0);
                                string role = reader.GetString(1);

                                if (role == "admin")
                                {
                                    var adminWindow = new AdminTicketViewWindow();
                                    adminWindow.Show();
                                    Window.GetWindow(this)?.Close();
                                }
                                else
                                {
                                    var ticketWindow = new TicketCreationWindow(userId, nomUtilisateur);
                                    ticketWindow.Show();
                                    Window.GetWindow(this)?.Close();
                                }

                            }
                            else
                            {
                                MessageBox.Show("Nom d'utilisateur ou mot de passe incorrect.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la connexion : {ex.Message}");
            }
        }
        private void GoToSubscribePage(object sender, RoutedEventArgs e)
        {
            _frame.Navigate(new SubscribePage(_frame));
        }

    }
}
