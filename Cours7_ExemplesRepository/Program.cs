using Repository;
using Repository.Models;

internal class Program
{
    private static void Main(string[] args)
    {
        //GestionnaireClient gestionnaireClient = new GestionnaireClient();
        //List<Client> listeClient = gestionnaireClient.ObtenirTous("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Exercices_Cours6;Trusted_Connection=true;TrustServerCertificate=true;");

        //foreach (Client client in listeClient) 
        //{
        //    Console.WriteLine(client.Id);
        //    Console.WriteLine(client.Nom);
        //    Console.WriteLine(client.Email);
        //    Console.WriteLine(client.Solde);
        //}

        //GestionnaireCommande gestionnaireCommande = new GestionnaireCommande();
        //List<Commande> listeCommandes = gestionnaireCommande.ObtenirTout("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Exercices_Cours6;Trusted_Connection=true;TrustServerCertificate=true;");

        //foreach (Commande commande in listeCommandes)
        //{
        //    Console.WriteLine(commande.Id);
        //    Console.WriteLine(commande.Montant);
        //    Console.WriteLine(commande.DateCommande);
        //    Console.WriteLine(commande.Description);
        //}

        string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Exercices_Cours6;Trusted_Connection=true;TrustServerCertificate=true;";
        IRepository<Client> iRepoClient = new RepositoryClientV2();
        IRepository<Commande> iRepoCommande = new RepositoryCommandeV2();
        List<Client> clients = iRepoClient.ObtenirTout(connectionString);
        List<Commande> commandes = iRepoCommande.ObtenirTout(connectionString);
    }
}