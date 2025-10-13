using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using LightsOutGame.ViewModels;

namespace LightsOutGame.Views
{
    public partial class AuthView : Window
    {
        public AuthView()
        {
            InitializeComponent();
            DataContext = new AuthViewModel();
        }
    }
}
