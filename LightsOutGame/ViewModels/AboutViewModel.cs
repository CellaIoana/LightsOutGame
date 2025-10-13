using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace LightsOutGame.ViewModels
{
    public class AboutViewModel : INotifyPropertyChanged
    {
        private string _studentName;
        private string _group;
        private string _specialization;

        public string StudentName
        {
            get => _studentName;
            set { _studentName = value; OnPropertyChanged(nameof(StudentName)); }
        }

        public string Group
        {
            get => _group;
            set { _group = value; OnPropertyChanged(nameof(Group)); }
        }

        public string Specialization
        {
            get => _specialization;
            set { _specialization = value; OnPropertyChanged(nameof(Specialization)); }
        }

        public AboutViewModel()
        {
            StudentName = "Cella myself";
            Group = "123";
            Specialization = "Computer Science";
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
