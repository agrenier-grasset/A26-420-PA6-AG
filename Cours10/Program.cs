List<Etudiant> etudiants =
[
    new("Alice", 18, 85, "Informatique"),
    new("Bob", 20, 72, "Sciences"),
    new("Chloé", 19, 92, "Informatique"),
    new("David", 21, 58, "Sciences"),
    new("Emma", 18, 72, "Arts"),
    new("Félix", 20, 85, "Informatique")
];

Console.WriteLine("===== WHERE =====");
var reussites = etudiants.Where(e => e.Note >= 60);

foreach (var e in reussites)
{
    Console.WriteLine($"{e.Nom} - {e.Note}");
}


Console.WriteLine("\n===== SELECT =====");
var noms = etudiants
    .Select(e => e.Nom);

foreach (var nom in noms)
{
    Console.WriteLine(nom);
}


Console.WriteLine("\n===== SELECT AVEC CALCUL =====");
var descriptions = etudiants.Select(e => $"{e.Nom} : {e.Note}%");

foreach (var description in descriptions)
{
    Console.WriteLine(description);
}


Console.WriteLine("\n===== ORDERBY =====");
var ordreCroissant = etudiants.OrderBy(e => e.Nom);

foreach (var e in ordreCroissant)
{
    Console.WriteLine($"{e.Nom} - {e.Nom}");
}


Console.WriteLine("\n===== ORDERBYDESCENDING =====");
var ordreDecroissant = etudiants
    .OrderByDescending(e => e.Note);

foreach (var e in ordreDecroissant)
{
    Console.WriteLine($"{e.Nom} - {e.Note}");
}


Console.WriteLine("\n===== THENBY =====");
var triMultiple = etudiants
    .OrderBy(e => e.Programme)
    .ThenBy(e => e.Nom);

foreach (var e in triMultiple)
{
    Console.WriteLine($"{e.Programme} - {e.Nom}");
}


Console.WriteLine("\n===== FIRST =====");
var premier = etudiants.First();
Console.WriteLine(premier.Nom);


Console.WriteLine("\n===== FIRSTORDEFAULT =====");
var introuvable = etudiants
    .FirstOrDefault(e => e.Nom == "Antoine");

Console.WriteLine(
    introuvable is null
        ? "Introuvable"
        : introuvable.Nom
);


Console.WriteLine("\n===== ANY =====");
Console.WriteLine(etudiants.Any(e => e.Note < 60));


Console.WriteLine("\n===== ALL =====");
Console.WriteLine(etudiants.All(e => e.Age >= 18));


Console.WriteLine("\n===== COUNT =====");
Console.WriteLine(etudiants.Count());


Console.WriteLine("\n===== COUNT AVEC CONDITION =====");
Console.WriteLine(etudiants.Count(e => e.Note >= 80));


Console.WriteLine("\n===== SUM =====");
Console.WriteLine(etudiants.Sum(e => e.Note));


Console.WriteLine("\n===== AVERAGE =====");
Console.WriteLine(etudiants.Average(e => e.Note));


Console.WriteLine("\n===== MINBY =====");
var moinsBon = etudiants.MinBy(e => e.Note);
Console.WriteLine($"{moinsBon?.Nom} - {moinsBon?.Note}");


Console.WriteLine("\n===== MAXBY =====");
var meilleur = etudiants.MaxBy(e => e.Note);
Console.WriteLine($"{meilleur?.Nom} - {meilleur?.Note}");


Console.WriteLine("\n===== TAKE =====");
var deuxPremiers = etudiants.Take(2);

foreach (var e in deuxPremiers)
{
    Console.WriteLine(e.Nom);
}


Console.WriteLine("\n===== SKIP =====");
var sansDeuxPremiers = etudiants.Skip(2);

foreach (var e in sansDeuxPremiers)
{
    Console.WriteLine(e.Nom);
}


Console.WriteLine("\n===== DISTINCT =====");
List<string> programmes =
[
    "Info",
    "Info",
    "Sciences",
    "Arts",
    "Arts"
];

foreach (var programme in programmes.Distinct())
{
    Console.WriteLine(programme);
}


Console.WriteLine("\n===== GROUPBY =====");

var groupes = etudiants.GroupBy(e => e.Programme);

foreach (var groupe in groupes)
{
    Console.WriteLine($"{groupe.Key} ({groupe.Count()} étudiants)");

    foreach (var e in groupe)
    {
        Console.WriteLine($"   {e.Nom}");
    }
}


Console.WriteLine("\n===== GROUPBY + AVERAGE =====");

var statistiques = etudiants
    .GroupBy(e => e.Programme)
    .Select(g => new
    {
        Programme = g.Key,
        Moyenne = g.Average(e => e.Note)
    });

foreach (var stat in statistiques)
{
    Console.WriteLine($"{stat.Programme} : {stat.Moyenne:F1}");
}


Console.WriteLine("\n===== SELECTMANY =====");

List<List<int>> notes =
[
    [10, 20],
    [30, 40],
    [50, 60]
];

var toutesLesNotes = notes.SelectMany(n => n);

foreach (var note in toutesLesNotes)
{
    Console.WriteLine(note);
}


Console.WriteLine("\n===== CONCAT =====");

int[] liste1 = [1, 2, 3];
int[] liste2 = [4, 5, 6];

foreach (var nombre in liste1.Concat(liste2))
{
    Console.WriteLine(nombre);
}


Console.WriteLine("\n===== CONTAINS =====");

var nomsRecherche =
    new List<string> { "Alice", "Bob", "Emma" };

Console.WriteLine(
    nomsRecherche.Contains("Bob")
);


Console.WriteLine("\n===== PAGINATION =====");

int page = 2;
int taillePage = 2;

var resultatPage = etudiants
    .Skip((page - 1) * taillePage)
    .Take(taillePage);

foreach (var e in resultatPage)
{
    Console.WriteLine(e.Nom);
}


Console.WriteLine("\n===== EXEMPLE COMPLET =====");

double moyenne = etudiants.Average(e => e.Note);

var meilleursQueLaMoyenne = etudiants
    .Where(e => e.Note > moyenne)
    .OrderByDescending(e => e.Note)
    .Select(e => new
    {
        e.Nom,
        e.Note
    });

foreach (var e in meilleursQueLaMoyenne)
{
    Console.WriteLine($"{e.Nom} - {e.Note}");
}


record Etudiant(
    string Nom,
    int Age,
    double Note,
    string Programme
);