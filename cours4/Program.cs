using System.Threading;

internal class Program
{
    // ==========================================================
    // 1. THREAD + JOIN
    // ==========================================================

    static void Telechargement()
    {
        Console.WriteLine("Téléchargement commencé.");

        // Simule un téléchargement long.
        Thread.Sleep(3000);

        Console.WriteLine("Téléchargement terminé.");
    }

    static void ExempleThreadJoin()
    {
        Console.WriteLine("===== THREAD + JOIN =====");

        Console.WriteLine("--- Sans thread ---");

        Telechargement();

        Console.WriteLine("L'utilisateur peut maintenant utiliser le programme.");

        Console.WriteLine();

        Console.WriteLine("--- Avec thread ---");

        Thread thread = new Thread(Telechargement);

        // Démarre le téléchargement dans un autre thread.
        thread.Start();

        Console.WriteLine("L'utilisateur peut continuer à utiliser le programme.");

        // Attend la fin du téléchargement avant de continuer.
        thread.Join();

        Console.WriteLine("Téléchargement confirmé.");
    }

    // ==========================================================
    // 2. AUTORESETEVENT
    // ==========================================================

    static AutoResetEvent caisse = new AutoResetEvent(false);

    static void ClientAuto()
    {
        Console.WriteLine($"{Thread.CurrentThread.Name} attend la caisse.");

        // Le thread reste bloqué jusqu'à un signal.
        caisse.WaitOne();

        Console.WriteLine($"{Thread.CurrentThread.Name} est servi.");
    }

    static void ExempleAutoResetEvent()
    {
        Console.WriteLine("\n===== AUTORESETEVENT =====");

        Console.WriteLine("--- Sans AutoResetEvent ---");

        Console.WriteLine("Deux clients arrivent.");
        Console.WriteLine("La caisse sert immédiatement sans attendre personne.");
        Console.WriteLine("Impossible de contrôler quel client passe.");

        Console.WriteLine();

        Console.WriteLine("--- Avec AutoResetEvent ---");

        Thread c1 = new Thread(ClientAuto);
        Thread c2 = new Thread(ClientAuto);

        c1.Name = "Client 1";
        c2.Name = "Client 2";

        c1.Start();
        c2.Start();

        Thread.Sleep(2000);

        Console.WriteLine("La caisse appelle un client.");

        // Débloque un seul thread.
        caisse.Set();

        Thread.Sleep(2000);

        Console.WriteLine("La caisse appelle un autre client.");

        // Débloque encore un seul thread.
        caisse.Set();

        c1.Join();
        c2.Join();
    }

    // ==========================================================
    // 3. MANUALRESETEVENT
    // ==========================================================

    static ManualResetEvent magasin = new ManualResetEvent(false);

    static void ClientManual()
    {
        Console.WriteLine($"{Thread.CurrentThread.Name} attend l'ouverture.");

        // Attend le signal d'ouverture.
        magasin.WaitOne();

        Console.WriteLine($"{Thread.CurrentThread.Name} entre.");
    }

    static void ExempleManualResetEvent()
    {
        Console.WriteLine("\n===== MANUALRESETEVENT =====");

        Console.WriteLine("--- Sans ManualResetEvent ---");

        Console.WriteLine("Chaque client décide lui-même quand entrer.");
        Console.WriteLine("Impossible de synchroniser l'ouverture du magasin.");

        Console.WriteLine();

        Console.WriteLine("--- Avec ManualResetEvent ---");

        Thread c1 = new Thread(ClientManual);
        Thread c2 = new Thread(ClientManual);
        Thread c3 = new Thread(ClientManual);

        c1.Name = "Client 1";
        c2.Name = "Client 2";
        c3.Name = "Client 3";

        c1.Start();
        c2.Start();
        c3.Start();

        Thread.Sleep(3000);

        Console.WriteLine("Le magasin ouvre.");

        // Débloque tous les clients.
        magasin.Set();

        c1.Join();
        c2.Join();
        c3.Join();
    }

    // ==========================================================
    // 4. MUTEX
    // ==========================================================

    static Mutex imprimante = new Mutex();

    static void ImprimerSansMutex()
    {
        Console.WriteLine($"{Thread.CurrentThread.Name} commence.");

        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"{Thread.CurrentThread.Name} imprime la page {i}");

            Thread.Sleep(300);
        }

        Console.WriteLine($"{Thread.CurrentThread.Name} termine.");
    }

    static void ImprimerAvecMutex()
    {
        // Attend que l'imprimante soit libre.
        imprimante.WaitOne();

        try
        {
            Console.WriteLine($"{Thread.CurrentThread.Name} commence.");

            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"{Thread.CurrentThread.Name} imprime la page {i}");

                Thread.Sleep(300);
            }

            Console.WriteLine($"{Thread.CurrentThread.Name} termine.");
        }
        finally
        {
            // Libère l'imprimante.
            imprimante.ReleaseMutex();
        }
    }

    static void ExempleMutex()
    {
        Console.WriteLine("\n===== MUTEX =====");

        Console.WriteLine("--- Sans Mutex ---");

        Thread t1 = new Thread(ImprimerSansMutex);
        Thread t2 = new Thread(ImprimerSansMutex);

        t1.Name = "PC1";
        t2.Name = "PC2";

        t1.Start();
        t2.Start();

        t1.Join();
        t2.Join();

        Console.WriteLine();
        Console.WriteLine("--- Avec Mutex ---");

        Thread t3 = new Thread(ImprimerAvecMutex);
        Thread t4 = new Thread(ImprimerAvecMutex);

        t3.Name = "PC1";
        t4.Name = "PC2";

        t3.Start();
        t4.Start();

        t3.Join();
        t4.Join();
    }

    // ==========================================================
    // 5. SEMAPHORE
    // ==========================================================

    static Semaphore stationnement = new Semaphore(3, 3);

    static void StationnerSansSemaphore()
    {
        Console.WriteLine($"{Thread.CurrentThread.Name} entre.");

        Thread.Sleep(3000);

        Console.WriteLine($"{Thread.CurrentThread.Name} quitte.");
    }

    static void StationnerAvecSemaphore()
    {
        // Attend qu'une place soit disponible.
        stationnement.WaitOne();

        try
        {
            Console.WriteLine($"{Thread.CurrentThread.Name} entre.");

            Thread.Sleep(3000);

            Console.WriteLine($"{Thread.CurrentThread.Name} quitte.");
        }
        finally
        {
            // Libère une place.
            stationnement.Release();
        }
    }

    static void ExempleSemaphore()
    {
        Console.WriteLine("\n===== SEMAPHORE =====");

        Console.WriteLine("--- Sans Semaphore ---");

        for (int i = 1; i <= 6; i++)
        {
            Thread voiture = new Thread(StationnerSansSemaphore);
            voiture.Name = $"Voiture {i}";
            voiture.Start();
        }

        Thread.Sleep(5000);

        Console.WriteLine();
        Console.WriteLine("--- Avec Semaphore (3 places) ---");

        for (int i = 1; i <= 6; i++)
        {
            Thread voiture = new Thread(StationnerAvecSemaphore);
            voiture.Name = $"Voiture {i}";
            voiture.Start();
        }

        Thread.Sleep(10000);
    }

    // ==========================================================
    // 6. WAITANY
    // ==========================================================

    static void ExempleWaitAny()
    {
        Console.WriteLine("\n===== WAITANY =====");

        AutoResetEvent serveur1 = new AutoResetEvent(false);
        AutoResetEvent serveur2 = new AutoResetEvent(false);
        AutoResetEvent serveur3 = new AutoResetEvent(false);

        Console.WriteLine("--- Sans WaitAny ---");
        Console.WriteLine("On attendrait tous les serveurs même si un répond déjà.");

        Console.WriteLine();

        Console.WriteLine("--- Avec WaitAny ---");

        new Thread(() =>
        {
            Thread.Sleep(5000);
            serveur1.Set();
        }).Start();

        new Thread(() =>
        {
            Thread.Sleep(2000);
            serveur2.Set();
        }).Start();

        new Thread(() =>
        {
            Thread.Sleep(4000);
            serveur3.Set();
        }).Start();

        // Attend le premier signal.
        int resultat = WaitHandle.WaitAny(
        [
            serveur1,
            serveur2,
            serveur3
        ]);

        Console.WriteLine($"Serveur {resultat + 1} a répondu en premier.");
    }

    // ==========================================================
    // 7. WAITALL
    // ==========================================================

    static void ExempleWaitAll()
    {
        Console.WriteLine("\n===== WAITALL =====");

        ManualResetEvent equipe1 = new ManualResetEvent(false);
        ManualResetEvent equipe2 = new ManualResetEvent(false);
        ManualResetEvent equipe3 = new ManualResetEvent(false);

        Console.WriteLine("--- Sans WaitAll ---");
        Console.WriteLine("Le professeur pourrait commencer à corriger avant la remise de toutes les équipes.");

        Console.WriteLine();

        Console.WriteLine("--- Avec WaitAll ---");

        new Thread(() =>
        {
            Thread.Sleep(2000);
            Console.WriteLine("Équipe 1 terminée");
            equipe1.Set();
        }).Start();

        new Thread(() =>
        {
            Thread.Sleep(4000);
            Console.WriteLine("Équipe 2 terminée");
            equipe2.Set();
        }).Start();

        new Thread(() =>
        {
            Thread.Sleep(6000);
            Console.WriteLine("Équipe 3 terminée");
            equipe3.Set();
        }).Start();

        // Attend tous les signaux.
        WaitHandle.WaitAll(
        [
            equipe1,
            equipe2,
            equipe3
        ]);

        Console.WriteLine("Toutes les équipes ont terminé.");
    }

    static void Main(string[] args)
    {
        ExempleThreadJoin();
        //ExempleAutoResetEvent();
        //ExempleManualResetEvent();
        //ExempleMutex();
        //ExempleSemaphore();
        //ExempleWaitAny();
        //ExempleWaitAll();
    }
}