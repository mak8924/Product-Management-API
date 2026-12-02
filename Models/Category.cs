using System.ComponentModel.DataAnnotations;

namespace API.Models
{
    // يمثل القسم الذي تنتمي إليه مجموعة من المنتجات
    public class Category
    {
        // المعرف الأساسي للقسم
        public int Id { get; set; }

        // اسم القسم
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // قائمة المنتجات التابعة لهذا القسم
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
