using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.HospitalManagement
{
    public class PatientOperations
    {
        static bool AddMore = true;
        static int id = 0;
        public static List<string> conditionTypes = new List<string>();
        static Dictionary<int, PatientRecord> patientData = new Dictionary<int, PatientRecord>();
        static Stack<string> emergencyPatients = new Stack<string>();
        static Queue<string> regularPatients = new Queue<string>();
        static Dictionary<string, string> DocPatAssignment = new Dictionary<string, string>();

        public static void patientManagement(Dictionary<int, DoctorRecord> doctorData)
        {
            while (AddMore)
            {
                if (id <= 20)
                {
                    Console.Write("Enter Patient's Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Enter Patient's age:");
                    int age = Convert.ToInt32(Console.ReadLine());

                    foreach (string conditionType in conditionTypes)
                    {
                        Console.WriteLine(conditionType);
                    }

                    Console.Write("Select from the above Categories: ");
                    string condition = Console.ReadLine();


                    string conditiontype = (conditionTypes.Contains(condition)) ? "emergency" : "regular";


                    if (conditiontype == "emergency")
                    {
                        emergencyPatients.Push(name);
                    }
                    else
                    {
                        regularPatients.Enqueue(name);
                    }

                    int prior = (conditiontype == "emergency") ? 1 : 2;

                    Console.Write("complaint: ");
                    string complaint = Console.ReadLine();

                    Console.Write("Entry time: ");
                    string time = Console.ReadLine();

                    id++;
                    var patient = new PatientRecord
                    {
                        Name = name,
                        Age = age,
                        ConditionType = conditiontype,
                        Complaint = complaint,
                        Time = time,
                        Priority = prior
                    };
                    patientData[id] = patient;

                    for (int a = 0; a < doctorData.Count; a++)
                    {
                        if (doctorData[a].Specialization == condition)
                        {
                            if (doctorData[a].isAvailable)
                            {
                                DocPatAssignment[doctorData[a].Name] = name;
                                doctorData[a].PatientsTreated++;
                                doctorData[a].isAvailable = false;
                                Console.WriteLine($"Dr. {doctorData[a].Name} is now treating {name} for {condition}");

                                if (emergencyPatients.Contains(name))
                                {
                                    emergencyPatients.Pop();
                                }
                                else if (regularPatients.Contains(name))
                                {
                                    regularPatients.Dequeue();
                                }
                                _ = DoctorOperations.TreatPatient(a, doctorData);
                            }
                            else
                            {
                                Console.WriteLine($"Dr. {doctorData[a].Name} is already treating a patient");
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Maximum number of patients added");
                }
                Console.WriteLine("Add Patient Again? (y/n)");
                string add = Console.ReadLine();
                AddMore = (add == "y");
            }
        }
    }
}
