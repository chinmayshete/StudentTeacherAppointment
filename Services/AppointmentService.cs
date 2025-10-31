using StudentTeacherAppointment.Data;
using StudentTeacherAppointment.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentTeacherAppointment.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly ApplicationDbContext _db;
        private readonly INotificationService _notifier;

        public AppointmentService(ApplicationDbContext db, INotificationService notifier)
        {
            _db = db;
            _notifier = notifier;
        }

        public async Task<Appointment> CreateAppointmentAsync(Appointment appt)
        {
            // Basic conflict check: same teacher and date/time
            var conflict = await _db.Appointments.AnyAsync(a => a.TeacherId == appt.TeacherId && a.AppointmentDate == appt.AppointmentDate && a.AppointmentTime == appt.AppointmentTime && a.Status != "Canceled");
            if (conflict) throw new InvalidOperationException("Selected slot is already booked.");

            _db.Appointments.Add(appt);
            await _db.SaveChangesAsync();

            // call notification API asynchronously (fire-and-forget pattern is avoided by awaiting)
            await _notifier.SendAppointmentNotificationAsync(appt.AppointmentId, "New appointment booked.");

            return appt;
        }
    }
}