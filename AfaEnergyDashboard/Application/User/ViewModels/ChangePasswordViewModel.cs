

using System.ComponentModel.DataAnnotations;

namespace AfaEnergyDashboard.Application.User.ViewModels
{
    public class ChangePasswordViewModel
    {
        [Display(Name = "رمز عبور فعلی")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string PreviousPassword { get; set; }

        [Display(Name = "رمز عبور")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string Password { get; set; }

        [Display(Name = "تکرار رمز عبور")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string ConfirmPassword { get; set; }
    }
}
