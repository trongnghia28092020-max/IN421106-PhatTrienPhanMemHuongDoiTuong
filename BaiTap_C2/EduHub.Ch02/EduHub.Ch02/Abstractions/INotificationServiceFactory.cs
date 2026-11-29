using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Abstractions;

using EduHub.Ch02.Infrastructure;

/// <summary>
/// Factory tạo dịch vụ thông báo theo kênh.
/// </summary>
public interface INotificationServiceFactory
{
    INotificationService Create(NotificationChannel channel);
}
