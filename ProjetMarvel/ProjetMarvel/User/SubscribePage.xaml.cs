using System;
using System.Windows;
using System.Windows.Controls;
using System.Data.SQLite;

namespace StarkIndustryApp
{
    public partial class SubscribePage : Page
    {
        private Frame _frame;
        private string dbPath = "C:\\Users\\strei\\Desktop\\projet marvel\\Database Marvel\\DatabaseMarvel\\identifier.sqlite";

        public SubscribePage(Frame frame)
        {
            InitializeComponent();
            _frame = frame;
        }
        
        private void RetourAccueil(object sender, RoutedEventArgs e)
        {
            _frame.Navigate(new LoginPage(_frame));
        }


        private void SubmitSubscription(object sender, RoutedEventArgs e)
        {
            string nomUtilisateur = NomUtilisateurTextBox.Text.Trim();
            string motDePasse = MotDePasseBox.Password.Trim();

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

                    string checkQuery = "SELECT COUNT(*) FROM utilisateur WHERE nom_utilisateur = @nom";
                    using (var checkCmd = new SQLiteCommand(checkQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@nom", nomUtilisateur);
                        long count = (long)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Ce nom d'utilisateur est déjà utilisé.");
                            return;
                        }
                    }

                    string insertQuery = "INSERT INTO utilisateur (nom_utilisateur, mot_de_passe, role) VALUES (@nom, @mdp, 'utilisateur')";
                    using (var insertCmd = new SQLiteCommand(insertQuery, connection))
                    {
                        insertCmd.Parameters.AddWithValue("@nom", nomUtilisateur);
                        insertCmd.Parameters.AddWithValue("@mdp", motDePasse);
                        insertCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Inscription réussie ! Vous pouvez maintenant vous connecter.");
                    _frame.Navigate(new LoginPage(_frame));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'inscription : {ex.Message}");
            }
        }
    }
}
