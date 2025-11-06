using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace _7.Pages
{
    public partial class Registr2 : Page
    {
        private List<Doctor> doctors = new List<Doctor>();
        public Doctor CurrentDoctor { get; set; } = new Doctor();

        public Registr2()
        {
            InitializeComponent();
            this.DataContext = CurrentDoctor;
            LoadDoctors();
        }

        private void LoadDoctors()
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
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            CurrentDoctor.Password = PasswordBox.Password;
        }

        private JsonSerializerOptions jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string confirmPassword = ConfirmPasswordBox.Password;

            if (confirmPassword != CurrentDoctor.Password)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }

            if (string.IsNullOrWhiteSpace(CurrentDoctor.LastName) ||
                string.IsNullOrWhiteSpace(CurrentDoctor.Name) ||
                string.IsNullOrWhiteSpace(CurrentDoctor.MiddleName) ||
                string.IsNullOrWhiteSpace(CurrentDoctor.Specialisation) ||
                string.IsNullOrWhiteSpace(CurrentDoctor.Password))
            {
                MessageBox.Show("Все поля обязательны для заполнения!");
                return;
            }

            Random random = new Random();
            int newId;
            do
            {
                newId = random.Next(10000, 99999);
            } while (doctors.Any(d => d.Id == newId));

            var newDoctor = new Doctor
            {
                Id = newId,
                LastName = CurrentDoctor.LastName,
                Name = CurrentDoctor.Name,
                MiddleName = CurrentDoctor.MiddleName,
                Specialisation = CurrentDoctor.Specialisation,
                Password = CurrentDoctor.Password
            };

            Directory.CreateDirectory("Doctors");
            string filePath = $"Doctors/D_{newId}.json";

            try
            {
                string json = JsonSerializer.Serialize(newDoctor, jsonOptions);
                File.WriteAllText(filePath, json);

                CurrentDoctor.LastName = "";
                CurrentDoctor.Name = "";
                CurrentDoctor.MiddleName = "";
                CurrentDoctor.Specialisation = "";
                CurrentDoctor.Password = "";
                PasswordBox.Password = "";
                ConfirmPasswordBox.Password = "";

                MessageBox.Show($"Врач зарегистрирован! ID: {newId}\nЗапомните ID для входа в систему.");

               
                NavigationService.Navigate(new ListPage(newDoctor));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void LastNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}