using System;

namespace Core.Entities;

public class Product : BaseEntity
{
   
 public string? Name { get; set; }
 public string? description { get; set; }
 public decimal Price { get; set; }
 public string? PictureUrl { get; set; }
 public string? Type { get; set; }
 public string? Brand { get; set; }
 public int QuantityInStock { get; set; } 
 
}
