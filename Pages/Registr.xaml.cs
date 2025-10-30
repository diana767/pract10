using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace _7.Pages
{
    public partial class Registr : Page

    {
      

        private List<Doctor> doctors = new List<Doctor>();

        public Registr()
        {
            InitializeComponent();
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

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            LoadDoctors();

            if (int.TryParse(LoginIdTextBox.Text, out int id))
            {
                var doctor = doctors.FirstOrDefault(d => d.Id == id);

                if (doctor != null && doctor.Password == LoginPasswordTextBox.Text)
                {
                    LoginIdTextBox.Text = "";
                    LoginPasswordTextBox.Text = "";

                    MessageBox.Show($"Добро пожаловать, {doctor.Name} {doctor.LastName}!");

                    
                    NavigationService.Navigate(new ListPage(doctor));
                }
                else
                {
                    MessageBox.Show("Неверный ID или пароль!");
                }
            }
            else
            {
                MessageBox.Show("Введите корректный ID!");
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Registr2());
        }
    }
}