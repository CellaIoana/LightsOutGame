using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using LightsOutGame.Commands;
using LightsOutGame.Models;
using LightsOutGame.Views; // Necesita pentru navigare

namespace LightsOutGame.ViewModels
{
    public class AuthViewModel : INotifyPropertyChanged
    {
        private string _username;
        private string _selectedAvatar;
        private ObservableCollection<string> _avatars;
        public ICommand DeleteAccountCommand { get; }


        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(nameof(Username)); }
        }

        public string SelectedAvatar
        {
            get => _selectedAvatar;
            set { _selectedAvatar = value; OnPropertyChanged(nameof(SelectedAvatar)); }
        }

        public ObservableCollection<string> Avatars
        {
            get => _avatars;
            set { _avatars = value; OnPropertyChanged(nameof(Avatars)); }
        }

        public ICommand CreateAccountCommand { get; }
        public ICommand LoginCommand { get; }
        public ICommand OpenAboutCommand { get; }

        private string userFilePath = "Data/users.txt";

        public AuthViewModel()
        {
            Avatars = new ObservableCollection<string> { "avatar1.png", "avatar2.png", "avatar3.png" };
            Username = string.Empty;
            SelectedAvatar = Avatars[0];

            CreateAccountCommand = new RelayCommand(o => CreateAccount());
            LoginCommand = new RelayCommand(o => Login());
            DeleteAccountCommand = new RelayCommand(o => DeleteAccount());
            OpenAboutCommand = new RelayCommand(o => OpenAbout());
        }

        private void CreateAccount()
        {
            if (string.IsNullOrWhiteSpace(Username))
            {
                MessageBox.Show("Please enter a username!", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Creăm folderul "Data" dacă nu există
            string directoryPath = Path.GetDirectoryName(userFilePath);
            if (!Directory.Exists(directoryPath))
                Directory.CreateDirectory(directoryPath);

            if (!File.Exists(userFilePath))
                File.WriteAllText(userFilePath, ""); // Evit blocarea fisierului

            // Verific daca userul deja exista
            var users = File.ReadAllLines(userFilePath)
                            .Select(line => line.Split(','))
                            .Select(parts => parts[0]);

            if (users.Contains(Username))
            {
                MessageBox.Show("This username already exists! Please choose another one.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            File.AppendAllText(userFilePath, $"{Username},{SelectedAvatar}\n");

            MessageBox.Show($"Account created successfully for {Username}!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Login()
        {
            if (string.IsNullOrWhiteSpace(Username))
            {
                MessageBox.Show("Please enter a username!", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!File.Exists(userFilePath))
            {
                MessageBox.Show("No users found! Please create an account first.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var users = File.ReadAllLines(userFilePath)
                            .Select(line => line.Split(','))
                            .Select(parts => new UserModel { Username = parts[0], AvatarPath = parts[1] });

            if (users.Any(u => u.Username == Username))
            {
                MessageBox.Show($"Welcome back, {Username}!", "Login Successful", MessageBoxButton.OK, MessageBoxImage.Information);

                // Navighez la fereastra principala a jocului
                LightsOutView gameWindow = new LightsOutView();
                gameWindow.Show();

                // Inchid fereastra curenta de login
                Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w is AuthView)?.Close();
            }
            else
            {
                MessageBox.Show("Invalid username! Please try again or create an account.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        //Sterge contul curent din usrs.txt, filtrand liniile care nu contin userul curent
        private void DeleteAccount()
        {
            if (File.Exists(userFilePath))
            {
                File.WriteAllLines(userFilePath, File.ReadAllLines(userFilePath).Where(line => !line.StartsWith(Username)));
                MessageBox.Show("Account deleted.");
            }
        }

        private void OpenAbout()
        {
            Views.AboutView aboutView = new Views.AboutView();
            aboutView.Show();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

