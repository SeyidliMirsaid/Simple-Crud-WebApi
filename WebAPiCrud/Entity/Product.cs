using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebAPiCrud.Entity
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Price { get; set; }
        public double Discount { get; set; } = 0;
        public string Category { get; set; } = string.Empty;
        public int Stock { get; set; }
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;
        public bool IsAvailable { get; set; } = true;
    }
}
