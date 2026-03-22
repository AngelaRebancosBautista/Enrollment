using System.ComponentModel.DataAnnotations;

namespace Enrollement.Model
{

    public class Student
    {
        public int StudentId { get; set; }

        [Required]
        [MaxLength(20)]
        public string StudentNo { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        public string Gender { get; set; }

        public DateTime BirthDate { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}