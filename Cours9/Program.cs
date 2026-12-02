internal class Program
{
    private static void Main(string[] args)
    {
        Action<string> bienvenue = prenom =>
        {
            Console.WriteLine($"Bienvenue {prenom} !");
        };

        bienvenue("Antoine");

        Predicate<int> estPositif = nombre =>
        {
            return nombre > 0;
        };

        Console.WriteLine(estPositif(10));
        Console.WriteLine(estPositif(-5));

        Func<int, int, int> calculerAire = (largeur, hauteur) =>
        {
            return largeur * hauteur;
        };

        double aire = calculerAire(5, 3);

        Console.WriteLine($"Aire : {aire}");
    }
}