using System.ComponentModel.DataAnnotations;

namespace WebApplication9.Areas.Admin.ViewModels.Reviews
{
    public class CreateReviewVM
    {
        [Required(ErrorMessage = "Content is required.")]
        [
            StringLength(200, ErrorMessage = "Content cannot be longer than 200 characters."),
            MinLength(3, ErrorMessage = "Content must be at least 3 characters long.")
        ]
        public string Comment { get; set; }
        [Required(ErrorMessage = "Product is required.")]
        public int ProductId { get; set; }

    }
}

