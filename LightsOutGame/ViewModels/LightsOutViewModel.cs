using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using LightsOutGame.Commands;
using LightsOutGame.Models;
using System.Windows;
using System.IO;


//Gestioneaza tabla de joc, mutariile, comenziile de UI, si deschiderea statisticiilor

namespace LightsOutGame.ViewModels
{
    public class LightsOutViewModel : INotifyPropertyChanged
    {
        private int _rows = 5;
        private int _columns = 5;
        private Random _random = new Random(); //pt generarea aleatorie a starii initiale a butoanelor
        //folosit pentru a decide daca o celula e "aprinsa" (true) sau "stinsa" (false)

        private int _moveCount = 0;
        private string statisticsFilePath = "Data/statistics.txt";

        public ObservableCollection<CellModel> Board { get; set; }

        public int Rows
        {
            get => _rows;
            set { _rows = value; OnPropertyChanged(nameof(Rows)); }
        }

        public int Columns
        {
            get => _columns;
            set { _columns = value; OnPropertyChanged(nameof(Columns)); }
        }
        //la rows si columns am facut argumentul evenimentului OnPropertyChanged ca sa putem schimba din settings

        public ICommand ToggleCommand { get; }
        public ICommand ResetCommand { get; }
        public ICommand ExitCommand { get; }
        public ICommand OpenStatisticsCommand { get; }
        public ICommand OpenSettingsCommand { get; }

        public LightsOutViewModel(int rows, int columns)
        {
            Rows = rows;
            Columns = columns;
            Board = new ObservableCollection<CellModel>();

            ToggleCommand = new RelayCommand(ToggleCell);
            ResetCommand = new RelayCommand(o => InitializeBoard());
            ExitCommand = new RelayCommand(o => Environment.Exit(0));
            OpenStatisticsCommand = new RelayCommand(o => OpenStatistics());
            OpenSettingsCommand = new RelayCommand(o => OpenSettings());

            InitializeBoard();
        }


        private void InitializeBoard()
        {
            Board.Clear();
            for (int i = 0; i < Rows * Columns; i++)
            {
                Board.Add(new CellModel { IsOn = _random.Next(2) == 1, ToggleCommand = ToggleCommand });  //fiecare celula este aprinsa sau stinsa aleator si primeste toggle ca sa se apese clicku pe ea
            }
            OnPropertyChanged(nameof(Board));
        }

        private void ToggleCell(object obj)
        {
            if (obj is CellModel cell)
            {
                _moveCount++; // crestem nr de miscari

                int index = Board.IndexOf(cell);
                if (index == -1) return;

              

                // Toggleaza(comuta) butonul selectat si vecinii lui
                Toggle(index);
                if (index % Columns != 0) Toggle(index - 1); // Stanga
                if (index % Columns != Columns - 1) Toggle(index + 1); // Dreapta
                if (index - Columns >= 0) Toggle(index - Columns); // Sus
                if (index + Columns < Rows * Columns) Toggle(index + Columns); // Jos

                if (IsGameCompleted())
                {
                    SaveStatistics("Success");
                    MessageBox.Show("You turned off all the lights!");
                }
            }
        }

        private void Toggle(int index)
        {
            Board[index].IsOn = !Board[index].IsOn;
            OnPropertyChanged(nameof(Board));
        }
        

        private void OpenStatistics()
        {
            Views.StatisticsView statisticsView = new Views.StatisticsView();
            statisticsView.Show();
        }

        private void OpenSettings()
        {
            Views.SettingsView settingsView = new Views.SettingsView();
            settingsView.Show();
        }

        private bool IsGameCompleted()
        {
            return Board.All(cell => !cell.IsOn);
        }

        private void SaveStatistics(string status)
        {
            if (_moveCount == 0) return;

            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm},{_moveCount},{status}";
            File.AppendAllText(statisticsFilePath, line + Environment.NewLine);
            _moveCount = 0;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
