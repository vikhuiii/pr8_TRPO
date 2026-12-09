using System;
using System.Collections.Generic;
using System.Text;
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
   
    public partial class main : Page
    {
        public main()
        {
            InitializeComponent();
            listWorkout.ItemsSource = MainWindow.Workouts;
            UpdateCount();
        }
        private void UpdateCount()
        {
            countText.Text = MainWindow.Workouts.Count.ToString();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            (Window.GetWindow(this) as MainWindow)?.MainFrame.Navigate(new WorkoutPage(null));
        }

        private void editBtn_Click(object sender, RoutedEventArgs e)
        {
            if (listWorkout.SelectedItem is Workout selected)
                (Window.GetWindow(this) as MainWindow)?.MainFrame.Navigate(new WorkoutPage(selected));
            else
                MessageBox.Show("Выберите тренировку для изменения!");

        }

        private void deleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (listWorkout.SelectedItem is Workout selected)
            {
                var result = MessageBox.Show("Точно удалить эту тренировку?", "", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    MainWindow.Workouts.Remove(selected); 
                    MainWindow.SaveData();
                    UpdateCount();
                }
            }
            else
            {
                MessageBox.Show("Выберите тренировку для удаления!");
            }
        }
    }
}
