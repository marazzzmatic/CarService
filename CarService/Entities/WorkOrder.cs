using System;
using System.Collections.Generic;

namespace CarService.Entities;

public partial class WorkOrder
{
    public int Id { get; set; }

    public int ScheduleId { get; set; }

    public string Complaints { get; set; } = null!;

    public string Diagnostics { get; set; } = null!;

    public string Conclusion { get; set; } = null!;

    public float WorkCost { get; set; }

    public bool IsClosed { get; set; }

    public DateTime? ClosedAt { get; set; }

    public virtual ScheduledAppointment Schedule { get; set; } = null!;
}
