using System.ComponentModel.DataAnnotations;

namespace FlashCardMemory.Web.Models
{
    /// <summary>
    /// Модель для форми входу глобального адміністратора.
    /// </summary>
    public class GlobalAdminLoginViewModel
    {
        [Required]
        [Display(Name = "Логін глобального адміністратора")]
        public string Login { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль глобального адміністратора")]
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Куди повернутися після успішного входу
        /// (Users або AppSettings).
        /// </summary>
        public string? ReturnUrl { get; set; }
    }
}
