using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hospitial.Models.Enum
{
    public class Doctor
    {
        public int DoctorID { get; set; }
        [Key]
        public string Name { get; set; }

        public string Speciality { get; set; }
        public int phoneNumber { get; set; }


        public static List<Doctor> DoctorsList = new List<Doctor>();


        public void addDoctor()
        {
            Doctor doctor = new Doctor();

            Console.WriteLine("Enter Doctor ID:");
            doctor.DoctorID = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Doctor Name:");
            doctor.Name = Console.ReadLine();

            Console.WriteLine("Enter Doctor Speciality");
            doctor.Speciality = Console.ReadLine();

            Console.WriteLine("Enter Phone Number:");
            doctor.phoneNumber = int.Parse(Console.ReadLine());

            DoctorsList.Add(doctor);
            Console.WriteLine("");

            Console.WriteLine("Doctor added successfully");

            
        }

        public static void searchDoctorBySpeciality()
        {
            Console.WriteLine("");
            Console.Write("Enter speciality name to search: ");
            string search = Console.ReadLine();

            bool found = false;

            foreach (var doc in DoctorsList)
            {
                if (doc.Speciality.ToLower() == search.ToLower())
                {
                    Console.WriteLine($"Doctor: {doc.Name} ({doc.Speciality})");
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine(" No doctors found with that speciality.");
        }
    

}
}
