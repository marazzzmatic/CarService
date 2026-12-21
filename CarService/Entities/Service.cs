using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CarService.Entities;

public partial class Service
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public float Price { get; set; }

[JsonIgnore]
    public virtual ICollection<ScheduledAppointment> ScheduledAppointments { get; set; } = new List<ScheduledAppointment>();
}
