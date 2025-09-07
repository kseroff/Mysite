using System.ComponentModel.DataAnnotations;
 
namespace MySite.Core.ViewModel
{
    public class RegisterModel
    {
        [Required(ErrorMessage ="Не указано Имя пользователя")]
        [Display(Name = "Имя пользователя")]
        public string UserName {get; set;}
         
        [Required(ErrorMessage = "Не указан пароль")]
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "Поле {0} должно иметь минимум {2} и максимум {1} символов.", MinimumLength = 5)]
        [Display(Name = "Пароль")]
        public string Password { get; set; }
         
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Пароль введен неверно")]
        [Display(Name = "Подтвердить пароль")]
        public string ConfirmPassword { get; set; }
    }
}