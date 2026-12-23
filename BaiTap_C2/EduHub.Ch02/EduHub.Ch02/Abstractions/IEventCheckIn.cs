using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Abstractions;

using EduHub.Ch02.Domain;

/// <summary>
/// Hợp đồng điểm danh sự kiện.
/// </summary>
public interface IEventCheckIn
{
    CheckIn CheckInMember(Guid registrationId, string method);
}
