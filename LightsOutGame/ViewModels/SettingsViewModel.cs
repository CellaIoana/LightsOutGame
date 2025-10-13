using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using LightsOutGame.Commands;

//responsabila de logica ferestrei de setari a jocului — mai exact, pentru alegerea si salvarea dimensiunii tablei de joc
//gestioneaza optiuniile de configurare ale utilizatorului si le salveaza intr-un fisier txt

namespace LightsOutGame.ViewModels
{
    public class SettingsViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<string> Sizes { get; set; }
        private string _selectedSize;
        private string settingsFilePath = "Data/settings.txt";

        public string SelectedSize
        {
            get => _selectedSize;
            set { _selectedSize = value; OnPropertyChanged(nameof(SelectedSize)); }
        }

        public ICommand SaveCommand { get; }

        public SettingsViewModel()
        {
            Sizes = new ObservableCollection<string> { "5x5", "10x10", "Custom" };
            LoadSettings();
            SaveCommand = new RelayCommand(o => SaveSettings());
        }

        //constructorul:
        //initializeaza lista sizes cu valori predefinite
        //incarca din fisier setarea anterioara daca exista
        //creeaza comanda SaveCommand, care leaga butonul din interfata de metoda SaveSettings()

        private void LoadSettings()
        {
            if (File.Exists(settingsFilePath))
                SelectedSize = File.ReadAllText(settingsFilePath);
            else
                SelectedSize = "5x5";
        }

        /// <summary>
        /// LoadSettings():
        /// verifica daca exista fisierul settings.txt
        /// daca da, il selecteaza
        /// altdel, da valoare lui SelectedSize de 5x5
        /// aceasta permite ca atunci cand ultilizatorul cand rev in aplicatie, sa aiba selectat deja in combobox
        /// </summary>

        private void SaveSettings()
        {
            File.WriteAllText(settingsFilePath, SelectedSize);
            MessageBox.Show("Settings saved!");
        }

        //suprascrie complet fisierul settings.txt cu noua val selectata

        //evenimentul notifica UI-ul cand SelectedSize se schimba
        //componenta esentiala pt DataBinding (ViewModel si XAML)

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
