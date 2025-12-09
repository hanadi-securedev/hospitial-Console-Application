using hospitial.Models.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Numerics;
using System.Runtime.ExceptionServices;
using System.Runtime.Serialization.Formatters;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace hospitial.Models
{
    public class Appointment
    {
        public int AppointmentID { get; set; }
        public DateOnly AppointmentDate { get; set; }

        [ForeignKey(nameof(Patient))]
        public int PatientID { get; set; }

        [ForeignKey(nameof(Doctor))]
        public string Name { get; set; }

        public static List<Appointment> appointment = new List<Appointment>();


        public void bookAppointment()
        {
            Appointment app = new Appointment();

            Console.WriteLine("Enter the AppointmentID");
            app.AppointmentID = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Patient National ID:");
            app.PatientID = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Doctor Name:");
            string doctorName = Console.ReadLine();

            Doctor foundDoctor = null;

            foreach (var d in Doctor.DoctorsList)
            {
                if (d.Name == doctorName)
                {
                    foundDoctor = d;
                    break;
                }
            }

            Console.Write("Enter Appointment Date (yyyy-mm-dd): ");
            string dateInput = Console.ReadLine();

            app.AppointmentDate = DateOnly.Parse(dateInput);

            appointment.Add(app);

            Console.WriteLine("Appointment booked successfully!");
        }
        Patient patient = null;
        Doctor doctor = null;
        public void viewpatientAppintment()
        {
           
            foreach (var d in Doctor.DoctorsList)
            {
                doctor = d;

                foreach (var p in Patient.patient)
                {
                    patient = p;
                    Console.WriteLine("Enter Patient National ID: ");
                    PatientID = int.Parse(Console.ReadLine());
                    foreach (var a in appointment)
                    {
                        if (a.PatientID == PatientID)
                        {
                            Console.WriteLine($"Appointments for {p.Name}:\r\n- Date: {a.AppointmentDate} | Doctor: {doctor.Name} | Specialty: {doctor.Speciality}\r\n");

                        }
                    }
                    
                }
            }
        
        }

        public void ViewAllAppointments()
        {
            foreach (var a in appointment)
            {
                foreach (var d in Doctor.DoctorsList)
                {
                    doctor = d;
                    foreach (var p in Patient.patient)
                    {
                        patient = p;
                        Console.WriteLine("All Booked Appointments:\r\n");
                        Console.WriteLine($"Patient: {p.Name} | Doctor: {d.Name} | Date: {a.AppointmentDate} | Specialty: {d.Speciality}\r\n");
                    }
                }
            }
        }
    }



}
