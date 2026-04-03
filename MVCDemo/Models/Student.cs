using System.ComponentModel.DataAnnotations;

namespace MVCDemo.Models
{
    public class Student
    {
        public int No { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }
        
        [Required(ErrorMessage = "Address is required.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "EMail is required.")]
        public string EMail { get; set; }

        [Required(ErrorMessage = "Age is required.")]
        [Range(20, 40, ErrorMessage = "Age value is incorrect!")]
        public int Age { get; set; }

        public bool IsEMailValidated { get; set; }
    }
}
