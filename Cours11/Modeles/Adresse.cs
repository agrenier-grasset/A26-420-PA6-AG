namespace Cours11.Modeles
{
    public class Adresse
    {
        public int Id { get; set; }

        public string Rue { get; set; } = string.Empty;

        public string Ville { get; set; } = string.Empty;

        public string CodePostal { get; set; } = string.Empty;

        public Client Client { get; set; } = null!;
    }
}
