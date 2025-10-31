using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentTeacherAppointment.Models
{
    public class Teacher
    {
        [Key]
        public int TeacherId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public User? User { get; set; }

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}
