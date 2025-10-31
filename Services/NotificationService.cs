using System.Net.Http.Json;

namespace StudentTeacherAppointment.Services
{
    public class NotificationService : INotificationService
    {
        private readonly HttpClient _httpClient;

        public NotificationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> SendAppointmentNotificationAsync(int appointmentId, string message)
        {
            var payload = new { AppointmentId = appointmentId, Message = message };
            var res = await _httpClient.PostAsJsonAsync("/", payload);
            return res.IsSuccessStatusCode;
        }
    }
}