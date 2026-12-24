using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AfaEnergyDashboard.Application.User.ViewModels
{
    public class UserViewModel
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "نام کاربری"), JsonPropertyName("نام کاربری")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [DataType(DataType.Password), Display(Name = "کلمه عبور")]
        [StringLength(16, ErrorMessage = "رمز عبور حداقل باید دارای {2} کاراکتر باشد", MinimumLength = 8)]
        [RegularExpression("^((?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])|(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[^a-zA-Z0-9])|(?=.*?[A-Z])(?=.*?[0-9])(?=.*?[^a-zA-Z0-9])|(?=.*?[a-z])(?=.*?[0-9])(?=.*?[^a-zA-Z0-9])).{8,16}$", ErrorMessage = "رمز عبور حداقل باید دارای 8 کاراکتر و شامل حروف بزرگ (A-Z), کوچک (a-z), عدد (0-9) و کاراکتر ویژه (!@#$%^&*) باشد")]
        public string Password { get; set; }

        [Display(Name = "تصویر پروفایل")]
        public string ImageUrl { get; set; }

        [Display(Name = "تصویر پروفایل")]
        public IFormFile ImageFile { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "نام"), JsonPropertyName("نام")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        [Display(Name = "نام خانوادگی"), JsonPropertyName("نام خانوادگی")]
        public string LastName { get; set; }
        public string Mobile { get; set; }
        public string FatherMobile { get; set; }
        public string MotherMobile { get; set; }
        public string Address { get; set; }
        public string NationalCode { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsEnable { get; set; }
        public string PostalCode { get; set; }
        public string FatherName { get; set; }
        public DateTime? BirthDate { get; set; }
        public string PersinBirthDate { get; set; }
        public string PersianRegisterDate { get; set; }
        public DateTime? RegisterDate { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public string PhoneNumber { get; set; }
        public int NumberofUnsuccessfulUserLogins { get; set; }
        public int NumberofUnsuccessfulUserCaptcha { get; set; }
        public string PersonalCode { get; set; }
        public long? BusinessStructureId { get; set; }
        public List<long> CompanyIds { get; set; } = new();
        public string BusinessStructure { get; set; }
        public string FullName { get { return FirstName + " " + LastName; } }
    }
}
