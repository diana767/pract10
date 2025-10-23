using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace _7
{
    public class Patient : INotifyPropertyChanged
    {
        private string _name = "";
        private string _lastName = "";
        private string _middleName = "";
        private string _birthday = "";
        private string _lastAppointment = "";
        private int _lastDoctor;
        private string _diagnosis = "";
        private string _recomendations = "";
        private int _id;
        private List<AppointmentHistory> _appointmentHistories = new List<AppointmentHistory>();

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(); }
        }

        public string MiddleName
        {
            get => _middleName;
            set { _middleName = value; OnPropertyChanged(); }
        }

        public string Birthday
        {
            get => _birthday;
            set { _birthday = value; OnPropertyChanged(); }
        }

        public string LastAppointment
        {
            get => _lastAppointment;
            set { _lastAppointment = value; OnPropertyChanged(); }
        }

        public int LastDoctor
        {
            get => _lastDoctor;
            set { _lastDoctor = value; OnPropertyChanged(); }
        }

        public string Diagnosis
        {
            get => _diagnosis;
            set { _diagnosis = value; OnPropertyChanged(); }
        }

        public string Recomendations
        {
            get => _recomendations;
            set { _recomendations = value; OnPropertyChanged(); }
        }

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

       
        public List<AppointmentHistory> AppointmentHistories
        {
            get => _appointmentHistories;
            set { _appointmentHistories = value; OnPropertyChanged(); }
        }

       
        public static List<Doctor> Doctors { get; set; } = new List<Doctor>();

        
        public static Doctor GetDoctorById(int doctorId)
        {
            return Doctors?.FirstOrDefault(d => d.Id == doctorId);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

    }


    public class AppointmentHistory
    {
        public string Date { get; set; } = "";
        public int DoctorId { get; set; }
        public string Diagnosis { get; set; } = "";
        public string Recomendations { get; set; } = "";

        public string DoctorLastName => Patient.GetDoctorById(DoctorId)?.LastName ?? "Не найден";
        public string DoctorName => Patient.GetDoctorById(DoctorId)?.Name ?? "Не найден";
        public string DoctorMiddleName => Patient.GetDoctorById(DoctorId)?.MiddleName ?? "Не найден";
        public string DoctorFullName => $"{DoctorLastName} {DoctorName} {DoctorMiddleName}";
    }
}