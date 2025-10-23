using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace _7.Pages
{
    public partial class Priom : Page
    {
        private List<Doctor> doctors = new List<Doctor>();
        private List<Patient> patients = new List<Patient>();
        public Patient CurrentPatient { get; set; } = new Patient();
        private Patient _originalPatient; 

        public Priom()
        {
            InitializeComponent();
            this.DataContext = this;
            LoadDoctorsAndPatients();
            Patient.Doctors = doctors;
        }

        private void LoadDoctorsAndPatients()
        {
            doctors.Clear();
            patients.Clear();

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

            if (Directory.Exists("Patients"))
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
            Patient.Doctors = doctors;
        }

        private void IzmButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentPatient.Id == 0)
            {
                MessageBox.Show("Сначала найдите пациента для редактирования!");
                return;
            }
            var patientsCollection = new System.Collections.ObjectModel.ObservableCollection<Patient>(patients);
            NavigationService.Navigate(new IzmPacient(patientsCollection, CurrentPatient));
        }

        private JsonSerializerOptions jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private void SearchPatientButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(SearchPatientTextBox.Text, out int id))
            {
                string filePath = $"Patients/P_{id}.json";
                if (File.Exists(filePath))
                {
                    try
                    {
                        string json = File.ReadAllText(filePath);
                        var patient = JsonSerializer.Deserialize<Patient>(json);

                        
                        _originalPatient = JsonSerializer.Deserialize<Patient>(json);

                       
                        CurrentPatient.Id = patient.Id;
                        CurrentPatient.Name = patient.Name;
                        CurrentPatient.LastName = patient.LastName;
                        CurrentPatient.MiddleName = patient.MiddleName;
                        CurrentPatient.Birthday = patient.Birthday;
                        CurrentPatient.LastAppointment = patient.LastAppointment;
                        CurrentPatient.LastDoctor = patient.LastDoctor;
                        CurrentPatient.Diagnosis = patient.Diagnosis;
                        CurrentPatient.Recomendations = patient.Recomendations;
                        CurrentPatient.AppointmentHistories = patient.AppointmentHistories ?? new List<AppointmentHistory>();

                        
                        PatientInfoText.Text = $"{patient.LastName} {patient.Name} {patient.MiddleName} - История приемов";

                       
                        DiagnosisTextBox.Text = "";
                        RecomendationsTextBox.Text = "";

                        MessageBox.Show($"Пациент найден: {patient.LastName} {patient.Name}\nКоличество приемов: {CurrentPatient.AppointmentHistories.Count}");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки пациента: {ex.Message}");
                    }
                }
                else
                {
                    MessageBox.Show("Пациент не найден!");
                }
            }
            else
            {
                MessageBox.Show("Введите корректный ID пациента!");
            }
        }

        private void SaveAppointmentButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentPatient.Id == 0)
            {
                MessageBox.Show("Сначала найдите пациента!");
                return;
            }

            if (string.IsNullOrWhiteSpace(DiagnosisTextBox.Text) || string.IsNullOrWhiteSpace(RecomendationsTextBox.Text))
            {
                MessageBox.Show("Заполните диагноз и рекомендации!");
                return;
            }

            var currentDoctor = doctors.FirstOrDefault();
            if (currentDoctor == null)
            {
                MessageBox.Show("Нет доступных врачей!");
                return;
            }

            
            var newAppointment = new AppointmentHistory
            {
                Date = DateTime.Now.ToString("dd.MM.yyyy"),
                DoctorId = currentDoctor.Id,
                Diagnosis = DiagnosisTextBox.Text,
                Recomendations = RecomendationsTextBox.Text
            };

            if (CurrentPatient.AppointmentHistories == null)
                CurrentPatient.AppointmentHistories = new List<AppointmentHistory>();

            CurrentPatient.AppointmentHistories.Add(newAppointment);

            CurrentPatient.LastAppointment = newAppointment.Date;
            CurrentPatient.LastDoctor = newAppointment.DoctorId;
            CurrentPatient.Diagnosis = newAppointment.Diagnosis;
            CurrentPatient.Recomendations = newAppointment.Recomendations;

            string filePath = $"Patients/P_{CurrentPatient.Id}.json";
            try
            {
                string json = JsonSerializer.Serialize(CurrentPatient, jsonOptions);
                File.WriteAllText(filePath, json);

                _originalPatient = JsonSerializer.Deserialize<Patient>(json);

                DiagnosisTextBox.Text = "";
                RecomendationsTextBox.Text = "";

                MessageBox.Show($"Прием сохранен! Всего приемов: {CurrentPatient.AppointmentHistories.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void ResetAppointmentButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentPatient.Id == 0)
            {
                MessageBox.Show("Сначала найдите пациента!");
                return;
            }

            if (_originalPatient == null)
            {
                MessageBox.Show("Нет данных для сброса!");
                return;
            }

            try
            {
                
                string filePath = $"Patients/P_{CurrentPatient.Id}.json";
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    var freshPatient = JsonSerializer.Deserialize<Patient>(json);

                   
                    CurrentPatient.Name = freshPatient.Name;
                    CurrentPatient.LastName = freshPatient.LastName;
                    CurrentPatient.MiddleName = freshPatient.MiddleName;
                    CurrentPatient.Birthday = freshPatient.Birthday;
                    CurrentPatient.LastAppointment = freshPatient.LastAppointment;
                    CurrentPatient.LastDoctor = freshPatient.LastDoctor;
                    CurrentPatient.Diagnosis = freshPatient.Diagnosis;
                    CurrentPatient.Recomendations = freshPatient.Recomendations;
                    CurrentPatient.AppointmentHistories = freshPatient.AppointmentHistories ?? new List<AppointmentHistory>();

                    
                    _originalPatient = freshPatient;

                  
                    DiagnosisTextBox.Text = "";
                    RecomendationsTextBox.Text = "";

                    MessageBox.Show("Данные сброшены к последней информации из файла!\nИстория приемов сохранена.");
                }
                else
                {
                    MessageBox.Show("Файл пациента не найден!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сбросе: {ex.Message}");
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}