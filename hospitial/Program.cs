using hospitial.Models;
using hospitial.Models.Enum;
using System.Diagnostics.Metrics;

namespace hospitial
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool finish = false;
            do
            {
                Console.WriteLine("Welcome to Oman Clinic Appointment System\r\n");

                Console.WriteLine("1. Register New Patient\r\n2. Add New Doctor\r\n3. Search Doctor by Specialty\r\n" +
                    "4. Book Appointment\r\n5. View Patient Appointments\r\n6. View All Appointments\r\n7. Exit\r\n");

                Console.WriteLine("Enter your choice : ");

                int value = int.Parse(Console.ReadLine());


                switch (value)
                {

                    case 1:
                        Console.WriteLine("-- Register New Patient --");
                        Patient patient = new Patient();
                        patient.addPatient();
                        break;

                    case 2:
                        Console.WriteLine("-- Add New Doctor --");
                        Doctor doctor = new Doctor();
                        doctor.addDoctor();

                        break;

                    case 3:
                        Console.WriteLine("-- Search Doctor by Specialty --\r\n");
                        Doctor nw = new Doctor();
                        Doctor.searchDoctorBySpeciality();
                        break;

                    case 4:
                        Console.WriteLine("-- Book Appointment --\r\n");
                        Appointment appointment = new Appointment();
                        appointment.bookAppointment();
                        break;

                    case 5:
                        Console.WriteLine("-- View Patient Appointments --");
                        Appointment a = new Appointment();
                        a.viewpatientAppintment();
                        break;

                    case 6:
                        Console.WriteLine("-- View All Appointments --");
                        Appointment aa = new Appointment();
                        aa.ViewAllAppointments();
                        break;

                    case 7:
                        finish = true;
                        Console.WriteLine("Thank you for using Oman Clinic Appointment System. Goodbye!\r\n");
                        break;


                }
            }while (!finish);

        }
    }
}
