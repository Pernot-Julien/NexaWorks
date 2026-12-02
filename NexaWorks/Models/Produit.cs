using System.ComponentModel.DataAnnotations;
namespace NexaWorks.Models

{
    public class Produit
    {
        [Key]   
        public int IdProduit { get; set; }

        public string NomProduit { get; set; } = string.Empty;

        // Un produit possède plusieurs versions
        public ICollection<VersionProduit> Versions { get; set; }
            = new List<VersionProduit>();
    }
}
