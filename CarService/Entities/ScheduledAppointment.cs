using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CarService.Entities;

public partial class ScheduledAppointment
{
    public int Id { get; set; }

    public DateOnly? CreatedDate { get; set; }

    public DateTime AppointmentTimestamp { get; set; }

    public int ClientId { get; set; }

    public int MasterId { get; set; }

    public int ServiceId { get; set; }

    public virtual Client Client { get; set; } = null!;

    public virtual User Master { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;

[JsonIgnore]
    public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
