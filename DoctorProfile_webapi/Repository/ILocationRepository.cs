using HospitalAppointment.Models;
using System.Collections.Generic;

namespace HospitalAppointment.Repository
{
    public interface ILocationRepository
    {
        IEnumerable<Location> GetAllLocations();
        Location GetLocationById(int id);
        IEnumerable<Location> GetDoctorsByCity(string city);
        IEnumerable<Location> GetLocationsByDoctorId(int doctorId); // ✅ ADD THIS
        void AddLocation(Location location);
        void UpdateLocation(Location location);
        void DeleteLocation(int id);
        void DeleteLocationsByDoctorId(int doctorId); // ✅ ADD THIS
        bool LocationExists(int id);
        bool DoctorExists(int doctorId);
    }
}
