using System.ComponentModel.DataAnnotations;

namespace API.DTOs
{
    // يمثل البيانات المطلوبة عند إضافة قسم أو تعديل اسمه
    public class CategoryDto
    {
        // اسم القسم
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
