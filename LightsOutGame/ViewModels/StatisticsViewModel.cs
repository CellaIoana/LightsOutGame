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

//Incarca din fisier statisticiile jocurilor jucate, le afiseaza intr un datagrid, si se permite inchiderea ferestrei
//Implementam INotifyPropertyChanged pentru ca binding-ul sa functioneze (tehnic, aici nu este neaparat folosit, dar e buna practica)

namespace LightsOutGame.ViewModels
{
    public class StatisticsViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<GameStatistics> Statistics { get; set; }
        public ICommand CloseCommand { get; }

        private string statisticsFilePath = "./../Data/statistics.txt";

        public StatisticsViewModel()
        {
            Statistics = new ObservableCollection<GameStatistics>();
            LoadStatistics();
            CloseCommand = new RelayCommand(o => CloseWindow());
        }

        private void LoadStatistics()
        {
            if (File.Exists(statisticsFilePath)) //verifica daca fisierul exista
            {
                var lines = File.ReadAllLines(statisticsFilePath); //daca exista, citeste fiecare linie
                foreach (var line in lines)
                {
                    var parts = line.Split(','); //imparte linia dupa virgula in 3 parti- data, nr de mutari, status(reusit sau abandonat)
                    if (parts.Length == 3)
                    {
                        Statistics.Add(new GameStatistics
                        {
                            Date = parts[0],
                            Moves = int.Parse(parts[1]),
                            Status = parts[2]
                        });  //creeaza obiecte GameStatistics si le adauga in colectia de Statistics
                    }
                }
            }
        }

        //aceasta colectie este apoi afisata automat intr un datagrid(in StatisticsView.xaml) prin ItemsSource="{Binding Statistics}"

        private void CloseWindow()
        {
            Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w is Views.StatisticsView)?.Close();
        }

        //cauta prima fereastra de tip StatisticsView care e deschisa
        //o inchide daca e gasita
        //e legata de butonul "Close" din fereastra prin Command="{Binding CloseCommand}"

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    //Evenimentul notifica UI-ul daca s-a modificat o proprietate
    //In aceasta clasa, OnPropertyChanged este pregatit, dar nu este neaparat necesar pentru Statistics, 
    //pt ca ObservableCollection actualizeaza automat UI-ul

    public class GameStatistics
    {
        public string Date { get; set; }
        public int Moves { get; set; }
        public string Status { get; set; }
    }

    //reprezinta o linie din tabel
    //folosita ca model de date(Model) pt ObservableCollection<GameStatistics>
}
