using System.ComponentModel.DataAnnotations;

namespace StudentTeacherAppointment.Models
{
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }

        public int TeacherId { get; set; }
        public int StudentId { get; set; }

        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public string? Purpose { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Confirmed, Canceled
    }
}
