using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Abstractions;

using EduHub.Ch02.Domain;

/// <summary>
/// Observer nhận thông báo khi có sự kiện mới được tạo.
/// </summary>
public interface IEventObserver
{
    void OnEventCreated(Event ev, Club club);
}
