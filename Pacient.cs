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

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}