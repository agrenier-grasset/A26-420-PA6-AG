namespace Cours11.Modeles
{
    public class Commande
    {
        public int Id { get; set; }

        public DateTime DateCommande { get; set; }

        public int ClientId { get; set; }

        public Client Client { get; set; } = null!;
    }
}
