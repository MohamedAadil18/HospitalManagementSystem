using HospitalManagementSystem.HospitalManagement;
class Program
{
    public static async Task Main()
    {
        var doctorData = DoctorOperations.Doctorwork();
        PatientOperations.patientManagement(doctorData);
        DoctorOperations.patientsTreatedByDay(doctorData);
    }

}
