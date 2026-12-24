using System.ComponentModel.DataAnnotations;


namespace AfaEnergyDashboard.Application.User.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است"), Display(Name = "نام کاربری")]
        [RegularExpression(@"^[a-zA-Z0-9]*$", ErrorMessage = "فقط حروف و اعداد انگلیسی مجاز است")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [DataType(DataType.Password)]
        [Display(Name = "کلمه عبور")]
        [RegularExpression(@"^[a-zA-Z0-9@#$%^&*!_]+$", ErrorMessage = "فقط حروف انگلیسی، اعداد و کاراکترهای @ # $ % ^ & * ! _ مجاز است")]
        public string Password { get; set; }

        [Display(Name = "مرا به خاطر بسپار")]
        public bool RememberMe { get; set; }
        public string ReturnUrl { get; set; }
        public int NumberofUnsuccessfulUserLogins { get; set; }
        public int NumberofUnsuccessfulUserCaptcha { get; set; }
    }
}
