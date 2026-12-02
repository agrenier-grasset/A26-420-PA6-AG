using Cours11.Modeles;
using Microsoft.EntityFrameworkCore;

namespace Cours11;

public partial class ExercicesCours11Context : DbContext
{
    public DbSet<Client> Clients { get; set; }
    public DbSet<Commande> Commandes { get; set; }
    public DbSet<CommandeDetail> CommandeDetails { get; set; }
    public DbSet<Adresse> Adresses { get; set; }

    public ExercicesCours11Context()
    {
    }

    public ExercicesCours11Context(DbContextOptions<ExercicesCours11Context> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=ExercicesCours11;Trusted_Connection=True;MultipleActiveResultSets=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        OnModelCreatingPartial(modelBuilder);
        modelBuilder.Entity<CommandeDetail>()
            .HasKey(cd => new
            {
                cd.CommandeId,
                cd.ProduitId
            });

        modelBuilder.Entity<Client>()
            .HasOne(c => c.Adresse)
            .WithOne(a => a.Client)
            .HasForeignKey<Adresse>(a => a.Id);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
