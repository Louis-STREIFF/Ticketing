namespace StarkIndustryApp
{
    public class Ticket
    {
        public long id_ticket { get; set; }
        public string nom_ticket { get; set; }
        public string demande { get; set; }
        public string date_creation { get; set; }
        public string nom_utilisateur { get; set; }
        public string technicien { get; set; }
        public string numero_ticket { get; set; }
        public string categorie { get; set; }
        public string service { get; set; }
        public string statut { get; set; }
        public string priorite { get; set; }
        
        public string closed_at_utc { get; set; }


        public Ticket(long id, string nom, string demande, string dateCreation, string nomUtilisateur, string technicien, string categorie, string service, string statut, string priorite)
        {
            id_ticket = id;
            nom_ticket = nom;
            this.demande = demande;
            date_creation = dateCreation;
            nom_utilisateur = nomUtilisateur;
            this.technicien = technicien;
            this.categorie = categorie;
            this.service = service;
            this.statut = statut;
            this.priorite = priorite;
        }
    }
}
