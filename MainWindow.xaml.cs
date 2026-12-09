using System.Collections.ObjectModel;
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

namespace pr8
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static ObservableCollection<Workout> Workouts { get; set; } = new ObservableCollection<Workout>();
        private static readonly string FilePath = "workouts.json";
        public MainWindow()
        {
            InitializeComponent();
            LoadData();
            MainFrame.Navigate(new main());
        }
        public static void LoadData()
        {
            if (File.Exists(FilePath))
            {
                try
                {
                    string json = File.ReadAllText(FilePath);
                    var loaded = JsonSerializer.Deserialize<ObservableCollection<Workout>>(json);
                    if (loaded != null) Workouts = loaded;
                }
                catch
                {
                    Workouts = new ObservableCollection<Workout>();
                }
            }
        }
        public static void SaveData()
        {
            string json = JsonSerializer.Serialize(Workouts, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }
    }
}