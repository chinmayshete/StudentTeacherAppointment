using System.ComponentModel.DataAnnotations;

namespace StudentTeacherAppointment.Models
{
    public class TeacherAvailability
    {
        [Key]
        public int AvailabilityId { get; set; }

        public int TeacherId { get; set; }
        public int DayOfWeek { get; set; } // 1=Monday
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }
}
