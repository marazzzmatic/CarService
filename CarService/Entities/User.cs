using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CarService.Entities;

public partial class User
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string MiddleName { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int RoleId { get; set; }

[JsonIgnore]
    public virtual UserRole? Role { get; set; }

[JsonIgnore]
    public virtual ICollection<ScheduledAppointment> ScheduledAppointments { get; set; } = new List<ScheduledAppointment>();
}
