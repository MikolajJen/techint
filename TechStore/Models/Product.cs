using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace TechStore.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Product description is required.")]
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0.01", "9999999.99")]
        public decimal Price { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        // Ilość w magazynie
        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        // Czy aktualnie można kupić
        public bool IsActive { get; set; } = true;

        // Data dodania do bazy danych
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Klucz obcy do kategorii
        public int CategoryId { get; set; }

        // Właściwość nawigacyjna umożliwiająca dostęp do danych kategorii.
        public Category Category { get; set; } = null!;
    }
}