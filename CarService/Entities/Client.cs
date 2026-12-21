using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CarService.Entities;

public partial class Client
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string PassportNumber { get; set; } = null!;

    public string PassportSeries { get; set; } = null!;

    public string DrivingLicense { get; set; } = null!;

    public string? CarVinNum { get; set; }

[JsonIgnore]
    public virtual ICollection<ScheduledAppointment> ScheduledAppointments { get; set; } = new List<ScheduledAppointment>();
}
