using System;
using System.Collections.Generic;

namespace LinqModule.Models.Clinic;

public partial class Appointment
{
    public int Id { get; set; }

    public int DoctorId { get; set; }

    public int PatientId { get; set; }

    public DateTime AppointmentDate { get; set; }

    public decimal? Cost { get; set; }
}
