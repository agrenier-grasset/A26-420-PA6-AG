===============================================================================
INSTALLATION
===============================================================================

# Installer l'outil EF globalement
dotnet tool install --global dotnet-ef

# Mettre à jour l'outil EF
dotnet tool update --global dotnet-ef

# Vérifier la version
dotnet ef --version

# Package SQL Server
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.15

# Package EF Tools
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 10.0.15


===============================================================================
CRÉER UNE NOUVELLE BD DEPUIS RIEN (CODE FIRST)
===============================================================================

# 1. Créer une ou plusieurs entités

public class Client
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
}

# 2. Créer un DbContext

using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<Client> Clients => Set<Client>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            @"Server=(localdb)\MSSQLLocalDB;
              Database=MaNouvelleDb;
              Trusted_Connection=True;");
    }
}

# 3. Créer la migration

dotnet ef migrations add InitialCreate

# ou

Add-Migration InitialCreate

# 4. Créer la base de données

dotnet ef database update

# ou

Update-Database

# Résultat :
# - Création de la base MaNouvelleDb
# - Création des tables (Clients, etc.)
# - Création de __EFMigrationsHistory


===============================================================================
DBCONTEXT
===============================================================================

# Voir les DbContext disponibles

dotnet ef dbcontext list

# Informations du DbContext

dotnet ef dbcontext info


===============================================================================
MIGRATIONS - DOTNET EF
===============================================================================

# Créer une migration

dotnet ef migrations add InitialCreate

# Créer une migration après modification du modèle

dotnet ef migrations add AjoutClient

# Voir les migrations

dotnet ef migrations list

# Retirer la dernière migration (non appliquée)

dotnet ef migrations remove

# Appliquer toutes les migrations

dotnet ef database update

# Appliquer jusqu'à une migration précise

dotnet ef database update InitialCreate

# Revenir à une migration précise

dotnet ef database update AjoutClient

# Revenir à une base vide

dotnet ef database update 0

# Supprimer la base

dotnet ef database drop

# Supprimer la base sans confirmation

dotnet ef database drop --force


===============================================================================
MIGRATIONS - PACKAGE MANAGER CONSOLE (VISUAL STUDIO)
===============================================================================

# Créer une migration

Add-Migration InitialCreate

# Créer une migration après modification du modèle

Add-Migration AjoutClient

# Voir les migrations

Get-Migration

# Retirer la dernière migration

Remove-Migration

# Appliquer toutes les migrations

Update-Database

# Appliquer jusqu'à une migration précise

Update-Database InitialCreate

# Revenir à une migration précise

Update-Database AjoutClient

# Revenir à une base vide

Update-Database 0

# Générer un script SQL

Script-Migration

# Générer entre deux migrations

Script-Migration InitialCreate AjoutClient

# Supprimer la base

Drop-Database


===============================================================================
GÉNÉRATION DE SCRIPT SQL
===============================================================================

# Script SQL complet

dotnet ef migrations script

# Script entre deux migrations

dotnet ef migrations script InitialCreate AjoutClient

# Script idempotent (production)

dotnet ef migrations script --idempotent


===============================================================================
DATABASE FIRST (SCAFFOLD)
===============================================================================

# Générer DbContext et modèles

dotnet ef dbcontext scaffold \
"Server=(localdb)\MSSQLLocalDB;Database=MaBase;Trusted_Connection=True;" \
Microsoft.EntityFrameworkCore.SqlServer

# Nom personnalisé du DbContext

dotnet ef dbcontext scaffold \
"Server=(localdb)\MSSQLLocalDB;Database=MaBase;Trusted_Connection=True;" \
Microsoft.EntityFrameworkCore.SqlServer \
--context AppDbContext

# Générer les entités dans Models

dotnet ef dbcontext scaffold \
"Server=(localdb)\MSSQLLocalDB;Database=MaBase;Trusted_Connection=True;" \
Microsoft.EntityFrameworkCore.SqlServer \
--output-dir Models

# Générer le DbContext dans Data

dotnet ef dbcontext scaffold \
"Server=(localdb)\MSSQLLocalDB;Database=MaBase;Trusted_Connection=True;" \
Microsoft.EntityFrameworkCore.SqlServer \
--context-dir Data

# Générer seulement certaines tables

dotnet ef dbcontext scaffold \
"Server=(localdb)\MSSQLLocalDB;Database=MaBase;Trusted_Connection=True;" \
Microsoft.EntityFrameworkCore.SqlServer \
--table Clients \
--table Commandes

# Écraser les fichiers existants

dotnet ef dbcontext scaffold \
"Server=(localdb)\MSSQLLocalDB;Database=MaBase;Trusted_Connection=True;" \
Microsoft.EntityFrameworkCore.SqlServer \
--force

# Ne pas générer OnConfiguring()

dotnet ef dbcontext scaffold \
"Server=(localdb)\MSSQLLocalDB;Database=MaBase;Trusted_Connection=True;" \
Microsoft.EntityFrameworkCore.SqlServer \
--no-onconfiguring


===============================================================================
MULTI-PROJETS
===============================================================================

# Créer une migration

dotnet ef migrations add InitialCreate \
--project Data \
--startup-project Web

# Appliquer les migrations

dotnet ef database update \
--project Data \
--startup-project Web

# PMC équivalent

Add-Migration InitialCreate -Project Data -StartupProject Web

Update-Database -Project Data -StartupProject Web


===============================================================================
WORKFLOW CODE FIRST TYPIQUE
===============================================================================

# Créer les entités

# Créer le DbContext

# Générer une migration

dotnet ef migrations add InitialCreate

# ou

Add-Migration InitialCreate

# Vérifier le fichier de migration généré

# Créer / mettre à jour la base

dotnet ef database update

# ou

Update-Database

# Vérifier les migrations

dotnet ef migrations list

# ou

Get-Migration


===============================================================================
WORKFLOW DATABASE FIRST TYPIQUE
===============================================================================

# La base existe déjà

# Générer les classes à partir de la BD

dotnet ef dbcontext scaffold \
"Server=(localdb)\MSSQLLocalDB;Database=GestionCommande;Trusted_Connection=True;" \
Microsoft.EntityFrameworkCore.SqlServer \
--context AppDbContext \
--output-dir Models \
--context-dir Data \
--no-onconfiguring \
--force