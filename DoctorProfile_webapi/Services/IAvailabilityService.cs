using HospitalAppointment.Models;
using System;
using System.Collections.Generic;

namespace HospitalAppointment.Services
{
    public interface IAvailabilityService
    {
        List<Availability> GetAll();
        IEnumerable<object> GetAvailabilityWithNames();

        Availability GetById(int id);
        void Add(Availability availability);
        void Update(Availability availability);
        void Delete(int id);
        List<Availability> SearchByDoctorId(int doctorId);
        List<Availability> SearchByLocationId(int locationId);
        List<Availability> SearchByLocationAndDoctorId(int locationId, int doctorId);
        List<Availability> SearchByDateAndDoctorId(DateTime date, int doctorId);
        List<Availability> SearchByDateDoctorLocation(DateTime date, int doctorId, int locationId);
    }
}