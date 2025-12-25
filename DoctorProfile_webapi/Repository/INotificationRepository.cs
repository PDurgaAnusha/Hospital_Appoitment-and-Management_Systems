using HospitalAppointment.Models;

public interface INotificationRepository
{
    IEnumerable<Notification> GetNotificationsByUserId(int userId);
    Notification GetNotificationById(int notificationId);
    void AddNotification(Notification notification);
    void UpdateNotification(Notification notification);
}