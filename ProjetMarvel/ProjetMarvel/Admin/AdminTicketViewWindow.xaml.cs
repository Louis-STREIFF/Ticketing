using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace StarkIndustryApp
{
    public partial class AdminTicketViewWindow : Window
    {
        private readonly string connectionString =
            "Data Source=\"C:\\Users\\strei\\Desktop\\projet marvel\\Database Marvel\\DatabaseMarvel\\identifier.sqlite\";Version=3;";

        private Ticket selectedTicket;

        public AdminTicketViewWindow()
        {
            InitializeComponent();

            this.Loaded += async (_, __) =>
            {
                _ = StartCleanupTimerAsync();
                await LoadTicketsAsync();
            };
        }
        private async Task LoadTicketsAsync()
        {
            try
            {
                var tickets = await Task.Run(() =>
                {
                    var list = new List<Ticket>();

                    using (var connection = new SQLiteConnection(connectionString))
                    {
                        connection.Open();

                        string query = @"
SELECT id_ticket, nom_ticket, demande, date_creation, nom_utilisateur,
       technicien, categorie, service, statut, priorite
FROM ticket;";

                        using (var cmd = new SQLiteCommand(query, connection))
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var ticket = new Ticket(
                                    reader.GetInt64(reader.GetOrdinal("id_ticket")),
                                    reader["nom_ticket"]?.ToString() ?? "",
                                    reader["demande"]?.ToString() ?? "",
                                    reader["date_creation"]?.ToString() ?? "",
                                    reader["nom_utilisateur"]?.ToString() ?? "",
                                    reader["technicien"]?.ToString() ?? "",
                                    reader["categorie"]?.ToString() ?? "",
                                    reader["service"]?.ToString() ?? "",
                                    reader["statut"]?.ToString() ?? "",
                                    reader["priorite"]?.ToString() ?? ""
                                );
                                list.Add(ticket);
                            }
                        }
                    }

                    return list;
                });

                TicketsDataGrid.ItemsSource = tickets;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des tickets : " + ex.Message);
            }
        }
        private async Task StartCleanupTimerAsync()
        {
            await Task.Delay(TimeSpan.FromSeconds(20));
            await RunCleanupAsync();

            var timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMinutes(3)
            };
            timer.Tick += async (s, e) => await RunCleanupAsync();
            timer.Start();
        }

        private Task RunCleanupAsync()
        {
            return Task.Run(() =>
            {
                try
                {
                    using (var connection = new SQLiteConnection(connectionString))
                    {
                        connection.Open();

                        var sql = @"
DELETE FROM ticket
WHERE statut IN ('fermé','Fermé','Ferme','ferme')
  AND closed_at_utc IS NOT NULL
  AND datetime(closed_at_utc) <= datetime('now','-1 minute');";

                        using (var cmd = new SQLiteCommand(sql, connection))
                            cmd.ExecuteNonQuery();
                    }
                }
                catch
                {
                    // silencieux
                }
            });
        }
        private void TicketsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedTicket = TicketsDataGrid.SelectedItem as Ticket;
            if (selectedTicket == null) return;

            SetComboBoxValue(StatutComboBox, selectedTicket.statut);
            SetComboBoxValue(PrioriteComboBox, selectedTicket.priorite);
            SetComboBoxValue(CategorieComboBox, selectedTicket.categorie);
            SetComboBoxValue(ServiceComboBox, selectedTicket.service);
            SetComboBoxValue(TechnicienComboBox, selectedTicket.technicien);
        }

        private void SetComboBoxValue(ComboBox comboBox, string value)
        {
            foreach (ComboBoxItem item in comboBox.Items)
            {
                if (item.Content?.ToString() == value)
                {
                    comboBox.SelectedItem = item;
                    break;
                }
            }
        }
        
        private void Retour_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new MainWindow();
            loginWindow.Show();
            this.Close();
        }
        private async void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedTicket == null)
            {
                MessageBox.Show("Veuillez sélectionner un ticket.");
                return;
            }

            string statut = (StatutComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
            string priorite = (PrioriteComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
            string categorie = (CategorieComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
            string service = (ServiceComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
            string technicien = (TechnicienComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();

            try
            {
                await Task.Run(() =>
                {
                    using (var connection = new SQLiteConnection(connectionString))
                    {
                        connection.Open();

                        const string updateQuery = @"
UPDATE ticket SET 
    statut = @statut,
    priorite = @priorite,
    categorie = @categorie,
    service = @service,
    technicien = @technicien,
    closed_at_utc = CASE 
        WHEN @statut IN ('fermé','Fermé','Ferme','ferme') THEN CURRENT_TIMESTAMP 
        ELSE NULL 
    END
WHERE id_ticket = @id";

                        using (var cmd = new SQLiteCommand(updateQuery, connection))
                        {
                            cmd.Parameters.AddWithValue("@statut", statut);
                            cmd.Parameters.AddWithValue("@priorite", priorite);
                            cmd.Parameters.AddWithValue("@categorie", categorie);
                            cmd.Parameters.AddWithValue("@service", service);
                            cmd.Parameters.AddWithValue("@technicien", technicien);
                            cmd.Parameters.AddWithValue("@id", selectedTicket.id_ticket);
                            cmd.ExecuteNonQuery();
                        }
                    }
                });

                MessageBox.Show("Ticket mis à jour avec succès !");
                await LoadTicketsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la mise à jour : " + ex.Message);
            }
        }
    }
}
