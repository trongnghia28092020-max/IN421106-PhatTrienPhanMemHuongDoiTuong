using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Infrastructure;

using EduHub.Ch02.Abstractions;

/// <summary>
/// Ghi log ra Console.
/// </summary>
public class ConsoleLogger : IAppLogger
{
    public void Info(string message) => Console.WriteLine($"[INFO] {message}");
    public void Warn(string message) => Console.WriteLine($"[WARN] {message}");
}
