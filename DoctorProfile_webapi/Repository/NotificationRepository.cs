using HospitalAppointment.Models;

public class NotificationRepository : INotificationRepository
{
    private readonly Appointment_BookingContext _context;

    public NotificationRepository(Appointment_BookingContext context)
    {
        _context = context;
    }

    public IEnumerable<Notification> GetNotificationsByUserId(int userId)
    {
        return _context.Notification
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToList();
    }

    public Notification GetNotificationById(int notificationId)
    {
        return _context.Notification.FirstOrDefault(n => n.NotificationId == notificationId);
    }

    public void AddNotification(Notification notification)
    {
        _context.Notification.Add(notification);
        _context.SaveChanges();
    }

    public void UpdateNotification(Notification notification)
    {
        _context.Notification.Update(notification);
        _context.SaveChanges();
    }
}



