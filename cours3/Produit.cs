
class Produit
{
    public string Nom { get; set; }
    public decimal Prix { get; set; }

    /// <summary>
    /// Constructeur de produit
    /// </summary>
    /// <param name="nom">Le nom du produit</param>
    /// <param name="prix">Le prix du produit</param>
    public Produit(string nom, decimal prix)
    {
        Nom = nom;
        Prix = prix;
    }

    public void Afficher()
    {
        Console.WriteLine($"{Nom} : {Prix} $");
    }

    public decimal GetPrix()
    {
        return Prix;
    }
}
