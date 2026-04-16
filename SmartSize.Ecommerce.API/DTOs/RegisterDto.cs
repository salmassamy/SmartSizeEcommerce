using System.ComponentModel.DataAnnotations;

namespace SmartSize.Ecommerce.API.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "الاسم بالكامل مطلوب")]
        public string? FullName { get; set; }

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "الباسورد يجب ألا يقل عن 8 حروف")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$",
        ErrorMessage = "الباسورد يجب أن يحتوي على حرف كبير، حرف صغير، ورقم على الأقل")]
        public string? Password { get; set; }
    }
}