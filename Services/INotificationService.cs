namespace StudentTeacherAppointment.Services
{
    public interface INotificationService
    {
        Task<bool> SendAppointmentNotificationAsync(int appointmentId, string message);
    }
}