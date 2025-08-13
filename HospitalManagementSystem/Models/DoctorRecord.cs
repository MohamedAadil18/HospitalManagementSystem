
namespace HospitalManagementSystem.Models
{
    public class DoctorRecord
    {
        public string Name { get; set; }
        public string Specialization { get; set; }
        public bool isAvailable { get; set; }
        public int PatientsTreated { get; set; }
    }
}
