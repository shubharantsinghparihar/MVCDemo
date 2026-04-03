using System.ComponentModel.DataAnnotations;

namespace MVCDemo.Models
{
    public class LoginUser
    {
        [Required(ErrorMessage = "User Name Can't be Empty!")]
        public string UserName { get; set; }


        [Required(ErrorMessage = "Password Name Can't be Empty!")]
        public string Password { get; set; }
    }
}
