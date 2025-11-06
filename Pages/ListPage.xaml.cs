using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace _7.Pages
{


    public partial class ListPage : Page
    {
        public ObservableCollection<Patient> Patients { get; set; } = new();
        public Patient SelectedPatient { get; set; }
        public Doctor CurrentDoctor { get; set; } = new Doctor();

        private List<Doctor> doctors = new List<Doctor>();
        private List<Patient> patients = new List<Patient>();

        public ListPage(Doctor doctor)
        {
            InitializeComponent();
            this.DataContext = this;
            CurrentDoctor = doctor;
            LoadDoctorsAndPatients();
            UpdateSystemInfo();

            this.Loaded += ListPage_Loaded;
        }


        private void ListPage_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshPatientsList();
        }

        private void LoadDoctorsAndPatients()
        {
            doctors.Clear();
            patients.Clear();
            Patients.Clear();

          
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
                        {
                            patients.Add(patient);
                            Patients.Add(patient); 
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки пациента: {ex.Message}");
                    }
                }
            }

           
            if (CurrentDoctor.Id == 0 && doctors.Count > 0)
            {
                CurrentDoctor = doctors.First();
            }
        }

        private void RefreshPatientsList()
        {
            
            var previouslySelectedId = SelectedPatient?.Id;

            patients.Clear();
            Patients.Clear();

            if (Directory.Exists("Patients"))
            {
                foreach (var file in Directory.GetFiles("Patients", "P_*.json"))
                {
                    try
                    {
                        string json = File.ReadAllText(file);
                        var patient = JsonSerializer.Deserialize<Patient>(json);
                        if (patient != null)
                        {
                            patients.Add(patient);
                            Patients.Add(patient);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки пациента: {ex.Message}");
                    }
                }
            }

           
            if (previouslySelectedId.HasValue)
            {
                SelectedPatient = Patients.FirstOrDefault(p => p.Id == previouslySelectedId.Value);
            }

            UpdateSystemInfo();
        }

        private void UpdateSystemInfo()
        {
            SystemInfoText.Text = $"Врачей: {doctors.Count}, Пациентов: {patients.Count}, Всего: {doctors.Count + patients.Count}";
        }

        private void DeleteItem_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Пациент не выбран");
                return;
            }

            bool confirm = MessageBox.Show(
                $"Вы действительно хотите удалить пациента: {SelectedPatient.LastName} {SelectedPatient.Name}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            ) == MessageBoxResult.Yes;

            if (confirm)
            {
                try
                {
                    
                    string filePath = $"Patients/P_{SelectedPatient.Id}.json";
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }
                    
                    patients.Remove(SelectedPatient);
                    Patients.Remove(SelectedPatient);

                    UpdateSystemInfo();
                    MessageBox.Show("Пациент успешно удален!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}");
                }
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddPacient(patients, CurrentDoctor));
        }

        private void Priom_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Priom());
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            RefreshPatientsList();
            MessageBox.Show("Список пациентов обновлен!");
        }
    }
}