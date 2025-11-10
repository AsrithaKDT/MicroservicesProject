using System;
using System.Collections.Generic;

namespace ProductService.Models;

public partial class Productinfo
{
    public int Id { get; set; }

    public string? ProdName { get; set; }

    public string? Category { get; set; }

    public decimal? Price { get; set; }
}
