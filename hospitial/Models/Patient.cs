using hospitial.Models.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hospitial.Models
{
    public class Patient
    {
        public int PatientID { get; set; }
        public string Name { get; set; }

        public int NationalID { get; set; }

        public int phoneNumber { get; set; }

        public static List<Patient> patient = new List<Patient>();


        public void addPatient ()
        {
            Patient p = new Patient();
          
            Console.WriteLine("Enter Patient ID:");

            p.PatientID = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Patient Name:");
             p.Name = Console.ReadLine();

            Console.WriteLine("Enter National ID: ");
            p.NationalID = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Phone Number: ");
            p.phoneNumber = int.Parse(Console.ReadLine());


            patient.Add(p);
            Console.WriteLine("Patient registered successfully!\r\n");
        }


    }
}
