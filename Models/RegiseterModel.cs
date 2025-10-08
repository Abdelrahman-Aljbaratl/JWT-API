using System.ComponentModel.DataAnnotations;

namespace JWTAPI_Template.Models
{
    public class RegiseterModel
    {
        [Required, StringLength(100)]
        public string FirstName { get; set; }


        [Required, StringLength(100)]
        public string LastName { get; set; }

        [Required, StringLength(50)]
        public string UserName { get; set; }

        [Required, StringLength(120)]
        [EmailAddress]
        public string Email { get; set; }

        [Required, StringLength(256)]
        public string Password { get; set; }
    }
}