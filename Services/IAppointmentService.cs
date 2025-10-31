using StudentTeacherAppointment.Models;

namespace StudentTeacherAppointment.Services
{
    public interface IAppointmentService
    {
        Task<Appointment> CreateAppointmentAsync(Appointment appt);
    }
}