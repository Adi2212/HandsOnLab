using System.ComponentModel.DataAnnotations;

namespace handsOnLab.Models
{
    public class LoginUser
    {
        [Required(ErrorMessage ="UserName can not be empty..")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password can not be empty..")]
        public string Password { get; set; }
    }
}
