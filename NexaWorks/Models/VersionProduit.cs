using System.ComponentModel.DataAnnotations;
namespace NexaWorks.Models

{
    public class VersionProduit
    {          
        [Key]
        public int IdVersion { get; set; }

        public string NumeroVersion { get; set; } = string.Empty;

        // Clé étrangère vers Produit
        public int IdProduit { get; set; }

        // Navigation vers Produit
        public Produit Produit { get; set; } = null!;

        // Plusieurs systèmes compatibles
        public ICollection<Systeme> Systemes { get; set; }
            = new List<Systeme>();

        // Plusieurs tickets peuvent concerner cette version
        public ICollection<Ticket> Tickets { get; set; }
            = new List<Ticket>();
    }
}
