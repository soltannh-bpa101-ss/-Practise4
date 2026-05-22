using System.ComponentModel.DataAnnotations;


namespace WebApplication9.Areas.Admin.ViewModels.Products
    {
    public class CreateProductVM
        {
            [Required(ErrorMessage = "Məhsulun adı mütləq yazılmalıdır.")]
            [MaxLength(100, ErrorMessage = "Ad maksimum 100 simvol ola bilər.")]
            public string Name { get; set; }

            [Required(ErrorMessage = "Qiymət mütləq qeyd olunmalıdır.")]
            [Range(0.01, 100000, ErrorMessage = "Qiymət 0-dan böyük olmalıdır.")]
            public decimal Price { get; set; }

            [Required(ErrorMessage = "Məhsul haqqında təsvir mütləqdir.")]
            [MaxLength(1000, ErrorMessage = "Təsvir maksimum 1000 simvol ola bilər.")]
            public string Description { get; set; }

            [Required(ErrorMessage = "Şəkil yükləmək mütləqdir.")] 
            public IFormFile ImageFile { get; set; }

            [Required(ErrorMessage = "Zəhmət olmasa bir kateqoriya seçin.")]
            public int CategoryId { get; set; }
        }
    }

