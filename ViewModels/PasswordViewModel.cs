using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace CipherVault.ViewModels
{
    public class PasswordViewModel
    {
        public int EntryId { get; set; }

        [Required(ErrorMessage = "Website is required.")]
        [StringLength(200)]
        public string Website { get; set; } = string.Empty;

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(150)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Notes { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        public int CategoryId { get; set; }
        public IEnumerable<SelectListItem>? Categories { get; set; }
    }
}