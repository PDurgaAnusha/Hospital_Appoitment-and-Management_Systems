using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalAppointment.Models
{
    public class Patient
    {
        [Key]
        public int PatientId { get; set; }

        public int UserId { get; set; }  // Foreign key only, no navigation

        [Required]
        [MinLength(3)]
        [MaxLength(100)]
        public string Name { get; set; }

        [StringLength(10)]
        public string Phone { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        public PatientGender Gender { get; set; }

        public DateTime Dob { get; set; }

        [MaxLength(255)]
        public string Address { get; set; }

        public enum PatientGender
        {
            Male,
            Female,
            Other
        }
    }
}