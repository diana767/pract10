using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _7
{
    public partial class MainWindow : Window
    {
        private List<Doctor> doctors = new List<Doctor>();
        private List<Patient> patients = new List<Patient>();

        public MainWindow()
        {
            InitializeComponent();
            LoadDoctorsAndPatients();
            UpdateSystemInfo();
        }

        private JsonSerializerOptions jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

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
        }

        private void UpdateSystemInfo()
        {
            SystemInfoText.Text = $"Врачей: {doctors.Count}, Пациентов: {patients.Count}, Всего: {doctors.Count + patients.Count}";
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            var doctor = (Doctor)Resources["CurrentDoctor"];
            if (ConfirmPasswordBox.Password != doctor.Password)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }

            if (string.IsNullOrWhiteSpace(doctor.LastName) ||
                string.IsNullOrWhiteSpace(doctor.Name) ||
                string.IsNullOrWhiteSpace(doctor.MiddleName) ||
                string.IsNullOrWhiteSpace(doctor.Specialisation) ||
                string.IsNullOrWhiteSpace(doctor.Password))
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
                LastName = doctor.LastName,
                Name = doctor.Name,
                MiddleName = doctor.MiddleName,
                Specialisation = doctor.Specialisation,
                Password = doctor.Password
            };

            Directory.CreateDirectory("Doctors");
            string filePath = $"Doctors/D_{newId}.json";

            try
            {
                string json = JsonSerializer.Serialize(newDoctor, jsonOptions);
                File.WriteAllText(filePath, json);
                doctors.Add(newDoctor);
                UpdateSystemInfo();

             
                doctor.LastName = "";
                doctor.Name = "";
                doctor.MiddleName = "";
                doctor.Specialisation = "";
                doctor.Password = "";
                ConfirmPasswordBox.Password = "";

                MessageBox.Show($"Врач зарегистрирован! ID: {newId}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(LoginIdTextBox.Text, out int id))
            {
                var doctor = doctors.FirstOrDefault(d => d.Id == id);
                if (doctor != null && doctor.Password == LoginPasswordTextBox.Text)
                {
                    var currentDoctor = (Doctor)Resources["CurrentDoctor"];
                    currentDoctor.Id = doctor.Id;
                    currentDoctor.Name = doctor.Name;
                    currentDoctor.LastName = doctor.LastName;
                    currentDoctor.MiddleName = doctor.MiddleName;
                    currentDoctor.Specialisation = doctor.Specialisation;
                    currentDoctor.Password = doctor.Password;

                   
                    LoginIdTextBox.Text = "";
                    LoginPasswordTextBox.Text = "";

                    MessageBox.Show($"Добро пожаловать, {doctor.Name}!");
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

                        var currentPatient = (Patient)Resources["CurrentPatient"];
                        currentPatient.Id = patient.Id;
                        currentPatient.Name = patient.Name;
                        currentPatient.LastName = patient.LastName;
                        currentPatient.MiddleName = patient.MiddleName;
                        currentPatient.Birthday = patient.Birthday;
                        currentPatient.LastAppointment = patient.LastAppointment;
                        currentPatient.LastDoctor = patient.LastDoctor;
                        currentPatient.Diagnosis = patient.Diagnosis;
                        currentPatient.Recomendations = patient.Recomendations;

                        
                        var existingPatient = patients.FirstOrDefault(p => p.Id == id);
                        if (existingPatient != null)
                        {
                            patients.Remove(existingPatient);
                        }
                        patients.Add(patient);

                        MessageBox.Show($"Пациент найден: {patient.LastName} {patient.Name}");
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

        private void AddPatientButton_Click(object sender, RoutedEventArgs e)
        {
            var patient = (Patient)Resources["CurrentPatient"];

           
            if (string.IsNullOrWhiteSpace(patient.LastName) ||
                string.IsNullOrWhiteSpace(patient.Name) ||
                string.IsNullOrWhiteSpace(patient.MiddleName) ||
                string.IsNullOrWhiteSpace(patient.Birthday))
            {
                MessageBox.Show("Заполните все обязательные поля пациента!");
                return;
            }

            Random random = new Random();
            int newId;
            do
            {
                newId = random.Next(1000000, 9999999);
            } while (patients.Any(p => p.Id == newId));

            var currentDoctor = (Doctor)Resources["CurrentDoctor"];

            
            var newPatient = new Patient
            {
                Id = newId,
                LastName = patient.LastName,
                Name = patient.Name,
                MiddleName = patient.MiddleName,
                Birthday = patient.Birthday,
                LastAppointment = DateTime.Now.ToString("dd.MM.yyyy"),
                LastDoctor = currentDoctor.Id, 
                Diagnosis = patient.Diagnosis,
                Recomendations = patient.Recomendations
            };

            Directory.CreateDirectory("Patients");
            string filePath = $"Patients/P_{newId}.json";

            try
            {
                string json = JsonSerializer.Serialize(newPatient, jsonOptions);
                File.WriteAllText(filePath, json);
                patients.Add(newPatient);
                UpdateSystemInfo();

                
                patient.LastName = "";
                patient.Name = "";
                patient.MiddleName = "";
                patient.Birthday = "";
                patient.Diagnosis = "";
                patient.Recomendations = "";

                MessageBox.Show($"Пациент добавлен! ID: {newId}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void SaveAppointmentButton_Click(object sender, RoutedEventArgs e)
        {
            var patient = (Patient)Resources["CurrentPatient"];
            if (patient.Id == 0)
            {
                MessageBox.Show("Сначала найдите пациента!");
                return;
            }

            var currentDoctor = (Doctor)Resources["CurrentDoctor"];
            if (currentDoctor.Id == 0)
            {
                MessageBox.Show("Сначала войдите в систему!");
                return;
            }

           
            patient.LastAppointment = DateTime.Now.ToString("dd.MM.yyyy");
            patient.LastDoctor = currentDoctor.Id; 

            string filePath = $"Patients/P_{patient.Id}.json";
            try
            {
                string json = JsonSerializer.Serialize(patient, jsonOptions);
                File.WriteAllText(filePath, json);

               
                var existingPatient = patients.FirstOrDefault(p => p.Id == patient.Id);
                if (existingPatient != null)
                {
                    patients.Remove(existingPatient);
                }
                patients.Add(patient);

                MessageBox.Show("Прием сохранен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void ResetAppointmentButton_Click(object sender, RoutedEventArgs e)
        {
            var patient = (Patient)Resources["CurrentPatient"];
            if (patient.Id == 0)
            {
                MessageBox.Show("Сначала найдите пациента!");
                return;
            }

            string filePath = $"Patients/P_{patient.Id}.json";
            if (File.Exists(filePath))
            {
                try
                {
                    string json = File.ReadAllText(filePath);
                    var originalPatient = JsonSerializer.Deserialize<Patient>(json);

                   
                    patient.Diagnosis = originalPatient.Diagnosis;
                    patient.Recomendations = originalPatient.Recomendations;

                    MessageBox.Show("Данные сброшены!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        
        private void RefreshPatientsButton_Click(object sender, RoutedEventArgs e)
        {
            LoadDoctorsAndPatients();
            UpdateSystemInfo();
            MessageBox.Show("Данные обновлены!");
        }
    }
}