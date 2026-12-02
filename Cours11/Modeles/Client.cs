using System.ComponentModel.DataAnnotations;

namespace Cours11.Modeles
{
    public class Client
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        public DateTime DateNaissance { get; set; }

        public DateTime DateCreation { get; set; }

        public List<Commande> Commandes { get; set; } = [];

        public Adresse Adresse { get; set; } = null!;
    }
}
