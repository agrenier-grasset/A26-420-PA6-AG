using Cours11;
using Cours11.Modeles;

internal class Program
{
    private static void Main(string[] args)
    {
        using ExercicesCours11Context db = new ExercicesCours11Context();

        var client = new Client
        {
            Nom = "Jean Tremblay",
            DateNaissance = new DateTime(1990, 5, 10),
            DateCreation = DateTime.Now,
            Adresse = new Adresse
            {
                Rue = "123 Rue Principale",
                Ville = "Montréal",
                CodePostal = "H1H 1H1"
            }
        };

        db.Clients.Add(client);
        db.SaveChanges();
    }
}