using System;
using System.Collections.Generic;

namespace Repository.Models;

public partial class Client
{
    public int Id { get; set; }

    public string Nom { get; set; } = null!;

    public string Email { get; set; } = null!;

    public decimal? Solde { get; set; }

    public virtual ICollection<Commande> Commandes { get; set; } = new List<Commande>();
}
