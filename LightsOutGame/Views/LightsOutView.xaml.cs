using LightsOutGame.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.IO;

namespace LightsOutGame.Views
{
    /// <summary>
    /// Interaction logic for LightsOutView.xaml
    /// </summary>
    public partial class LightsOutView : Window
    {
        public LightsOutView()
        {
            InitializeComponent();

            // citește setările din fișier
            string path = "Data/settings.txt";
            int rows = 5, columns = 5;

            if (File.Exists(path))
            {
                var setting = File.ReadAllText(path);
                if (setting == "10x10")
                {
                    rows = 10;
                    columns = 10;
                }
                else if (setting == "5x5")
                {
                    rows = 5;
                    columns = 5;
                }
                // extensibil: poți adăuga și custom 7x6, etc.
            }

            DataContext = new LightsOutViewModel(rows, columns);
        }

    }
}
