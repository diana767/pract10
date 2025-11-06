using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace _7.Pages
{
    public partial class AddPacient : Page
    {
        private List<Doctor> doctors = new List<Doctor>();
        private List<Patient> patients = new List<Patient>();
        public Patient CurrentPatient { get; set; } = new Patient();

        public AddPacient()
        {
            InitializeComponent();
            this.DataContext = CurrentPatient;
            LoadDoctorsAndPatients();
        }

        public AddPacient(List<Patient> patientList, Doctor currentDoctor)
        {
            InitializeComponent();
            this.DataContext = CurrentPatient;
            patients = patientList;
            LoadDoctorsAndPatients();
        }

        private JsonSerializerOptions jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private void AddPatientButton_Click(object sender, RoutedEventArgs e)
        {
           
            if (string.IsNullOrWhiteSpace(CurrentPatient.LastName) ||
                string.IsNullOrWhiteSpace(CurrentPatient.Name) ||
                string.IsNullOrWhiteSpace(CurrentPatient.MiddleName) ||
                string.IsNullOrWhiteSpace(CurrentPatient.Birthday))
            {
                MessageBox.Show("Заполните все обязательные поля пациента!");
                return;
            }

           
            if (!DateTime.TryParse(CurrentPatient.Birthday, out DateTime birthDate))
            {
                MessageBox.Show("Неверный формат даты рождения!");
                return;
            }

           
            if (birthDate > DateTime.Today)
            {
                MessageBox.Show("Дата рождения не может быть в будущем!");
                return;
            }

            
            if (birthDate < DateTime.Today.AddYears(-150))
            {
                MessageBox.Show("Дата рождения не может быть раньше 150 лет назад!");
                return;
            }

            Random random = new Random();
            int newId;
            do
            {
                newId = random.Next(1000000, 9999999);
            } while (patients.Any(p => p.Id == newId));

            var currentDoctor = doctors.FirstOrDefault();

            if (currentDoctor == null)
            {
                MessageBox.Show("Нет доступных врачей!");
                return;
            }

            var newPatient = new Patient
            {
                Id = newId,
                LastName = CurrentPatient.LastName,
                Name = CurrentPatient.Name,
                MiddleName = CurrentPatient.MiddleName,
                Birthday = CurrentPatient.Birthday,
                Phone = CurrentPatient.Phone,
                LastAppointment = DateTime.Now.ToString("dd.MM.yyyy"),
                LastDoctor = currentDoctor.Id,
                Diagnosis = CurrentPatient.Diagnosis,
                Recomendations = CurrentPatient.Recomendations
            };

            Directory.CreateDirectory("Patients");
            string filePath = $"Patients/P_{newId}.json";

            try
            {
                string json = JsonSerializer.Serialize(newPatient, jsonOptions);
                File.WriteAllText(filePath, json);
                patients.Add(newPatient);

                
                CurrentPatient.LastName = "";
                CurrentPatient.Name = "";
                CurrentPatient.MiddleName = "";
                CurrentPatient.Birthday = "";
                CurrentPatient.Phone = "";
                CurrentPatient.Diagnosis = "";
                CurrentPatient.Recomendations = "";

               
                CurrentPatient.OnPropertyChanged(nameof(CurrentPatient.Age));
                CurrentPatient.OnPropertyChanged(nameof(CurrentPatient.AgeStatus));

                MessageBox.Show($"Пациент добавлен! ID: {newId}\nВозраст: {newPatient.Age} лет ({newPatient.AgeStatus})");

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void LoadDoctorsAndPatients()
        {
            doctors.Clear();

            if (Directory.Exists("Doctors"))
            {
                foreach (var file in Directory.GetFiles("Doctors", "D_*.json"))
                {
                    try
                    {
                        string json = File.ReadAllText(file);
                        var doctor = JsonSerializer.Deserialize<Doctor>(json);
                        if (doctor != null)
                            doctors.Add(doctor);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки врача: {ex.Message}");
                    }
                }
            }

            if (patients.Count == 0 && Directory.Exists("Patients"))
            {
                foreach (var file in Directory.GetFiles("Patients", "P_*.json"))
                {
                    try
                    {
                        string json = File.ReadAllText(file);
                        var patient = JsonSerializer.Deserialize<Patient>(json);
                        if (patient != null)
                            patients.Add(patient);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки пациента: {ex.Message}");
                    }
                }
            }
        }

        
        private void BirthdayTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            
            CurrentPatient.OnPropertyChanged(nameof(CurrentPatient.Age));
            CurrentPatient.OnPropertyChanged(nameof(CurrentPatient.AgeStatus));
        }
    }
}