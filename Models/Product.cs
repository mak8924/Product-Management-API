using System.ComponentModel.DataAnnotations;

namespace API.Models
{
    // يمثل المنتج الذي سيتم تخزينه في قاعدة البيانات
    public class Product
    {
        // المعرف الأساسي للمنتج
        public int Id { get; set; }

        // اسم المنتج
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // وصف المنتج
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        // سعر المنتج
        [Range(0.01, 999999999)]
        public decimal Price { get; set; }

        // الكمية المتوفرة في المخزون
        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        // رقم القسم الذي ينتمي إليه المنتج
        public int CategoryId { get; set; }

        // القسم المرتبط بالمنتج
        public Category Category { get; set; } = null!;
    }
}
