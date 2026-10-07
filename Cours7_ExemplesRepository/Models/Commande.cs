using System;
using System.Collections.Generic;

namespace Repository.Models;

public partial class Commande
{
    public int Id { get; set; }

    public int ClientId { get; set; }

    public decimal Montant { get; set; }

    public string? Description { get; set; }

    public DateTime? DateCommande { get; set; }

    public virtual Client Client { get; set; } = null!;
}
