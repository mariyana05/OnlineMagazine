using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace OnlineShopWebApp.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [ValidateNever]
        public Shift Shift { get; set; }
        public List<Appointment> Appointments { get; set; } = new List<Appointment>();
        public string ShiftName { get; set; }

    //    public List<AppointmentInfo> GetScheduleWithAppointments(TimeSpan appointmentDuration)
    //    {
    //        return Shift.GetScheduleWithAppointments(Appointments, appointmentDuration);
    //    }
    //}

}
