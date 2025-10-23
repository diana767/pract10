using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace _7.Pages
{
    public partial class IzmPacient : Page
    {
        private ObservableCollection<Patient> _patientsCollection;
        private List<Patient> _patientsList;
        private Patient _currentPatient;
        private Patient _originalPatient;

        public IzmPacient(ObservableCollection<Patient> patientsCollection)
        {
            InitializeComponent();

            _patientsCollection = patientsCollection;
            _patientsList = patientsCollection.ToList();
            _currentPatient = _patientsList.FirstOrDefault() ?? new Patient();
            _originalPatient = ClonePatient(_currentPatient);

            DataContext = _currentPatient;
        }

        
        public IzmPacient(ObservableCollection<Patient> patientsCollection, Patient patientToEdit)
        {
            InitializeComponent();

            _patientsCollection = patientsCollection;
            _patientsList = patientsCollection.ToList();
            _currentPatient = patientToEdit ?? new Patient();
            _originalPatient = ClonePatient(_currentPatient);

            DataContext = _currentPatient;
        }

       
        private Patient ClonePatient(Patient patient)
        {
            if (patient == null) return new Patient();

            return new Patient
            {
                Id = patient.Id,
                LastName = patient.LastName,
                Name = patient.Name,
                MiddleName = patient.MiddleName,
                Birthday = patient.Birthday,
                LastAppointment = patient.LastAppointment,
                LastDoctor = patient.LastDoctor,
                Diagnosis = patient.Diagnosis,
                Recomendations = patient.Recomendations,
                AppointmentHistories = patient.AppointmentHistories?.ToList() ?? new List<AppointmentHistory>()
            };
        }

        private JsonSerializerOptions jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
          
            if (_originalPatient != null)
            {
                _currentPatient.LastName = _originalPatient.LastName;
                _currentPatient.Name = _originalPatient.Name;
                _currentPatient.MiddleName = _originalPatient.MiddleName;
                _currentPatient.Birthday = _originalPatient.Birthday;
                _currentPatient.LastAppointment = _originalPatient.LastAppointment;
                _currentPatient.LastDoctor = _originalPatient.LastDoctor;
            }

            NavigationService.GoBack();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
          
            if (string.IsNullOrWhiteSpace(_currentPatient.LastName) ||
                string.IsNullOrWhiteSpace(_currentPatient.Name) ||
                string.IsNullOrWhiteSpace(_currentPatient.Birthday))
            {
                MessageBox.Show("Заполните обязательные поля: Фамилия, Имя, Дата рождения!");
                return;
            }

            try
            {
              
                if (_currentPatient.Id != 0)
                {
                    string filePath = $"Patients/P_{_currentPatient.Id}.json";

                  
                    var existingPatient = _patientsList.FirstOrDefault(p => p.Id == _currentPatient.Id);
                    if (existingPatient != null)
                    {
                       
                        existingPatient.LastName = _currentPatient.LastName;
                        existingPatient.Name = _currentPatient.Name;
                        existingPatient.MiddleName = _currentPatient.MiddleName;
                        existingPatient.Birthday = _currentPatient.Birthday;
                        existingPatient.LastAppointment = _currentPatient.LastAppointment;
                        existingPatient.LastDoctor = _currentPatient.LastDoctor;

                        string json = JsonSerializer.Serialize(existingPatient, jsonOptions);
                        File.WriteAllText(filePath, json);

                        MessageBox.Show("Данные пациента успешно обновлены!");
                    }
                }
                else
                {
                    MessageBox.Show("Нельзя сохранить пациента без ID!");
                    return;
                }

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }
    }
}