using HospitalManagementSystem.Models;
namespace HospitalManagementSystem.HospitalManagement
{
    public class DoctorOperations
    {
        static int docId = 0;
        public static Dictionary<int, DoctorRecord> Doctorwork()
        {
            var doctorData = new Dictionary<int, DoctorRecord>();

            while (docId < 2)
            {
                Console.Write("Enter Doctor name: ");
                string docName = Console.ReadLine();

                Console.Write("Enter doctor specialization: ");
                string docStream = Console.ReadLine();
                PatientOperations.conditionTypes.Add(docStream);
                var DocData = new DoctorRecord
                {
                    Name = docName,
                    Specialization = docStream,
                    isAvailable = true,
                    PatientsTreated = 0
                };
                doctorData[docId] = DocData;
                docId++;
            }
            return doctorData;
        }
        public static void patientsTreatedByDay(Dictionary<int, DoctorRecord> doctorData)
        {
            for (int j = 0; j < doctorData.Count; j++)
            {
                Console.WriteLine($"Dr. {doctorData[j].Name} treated {doctorData[j].PatientsTreated} patients today");
            }
        }
        static public async Task TreatPatient(int index, Dictionary<int, DoctorRecord> doctorData)
        {
            await Task.Delay(10000);
            doctorData[index].isAvailable = true;
            Console.WriteLine($"Dr. {doctorData[index].Name} has finished treating the patient");
        }
    }
}

