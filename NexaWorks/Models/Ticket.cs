using System.ComponentModel.DataAnnotations;
namespace NexaWorks.Models

{
    public class Ticket
    {
        [Key]
        public int IdTicket { get; set; }

        public DateTime DateCreation { get; set; }

        public DateTime? DateResolution { get; set; }

        public string Statut { get; set; } = string.Empty;

        public string Probleme { get; set; } = string.Empty;

        public string? Resolution { get; set; }

        // Clé étrangère vers VersionProduit
        public int IdVersion { get; set; }

        public VersionProduit VersionProduit { get; set; } = null!;

        // Clé étrangère vers Systeme
        public int IdSysteme { get; set; }

        public Systeme Systeme { get; set; } = null!;
    }
}
