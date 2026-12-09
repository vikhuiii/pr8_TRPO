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
    /// <summary>
    /// Логика взаимодействия для WorkoutPage.xaml
    /// </summary>
    public partial class WorkoutPage : Page
    {
        private Workout _workout;
        private bool _isEdit;

        public WorkoutPage(Workout workout)
        {
            InitializeComponent();
            _isEdit = workout != null;
            _workout = workout ?? new Workout();

            this.DataContext = _workout;
            PageTitle.Text = _isEdit ? "Редактирование тренировки" : "Новая тренировка";

            if (_isEdit)
            {
                for (int i = 0; i < TypeBox.Items.Count; i++)
                {
                    if ((TypeBox.Items[i] as ComboBoxItem)?.Content.ToString() == _workout.Type)
                    {
                        TypeBox.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (Validation.GetHasError(DatePickerBox) ||
               Validation.GetHasError(TypeBox) ||
               Validation.GetHasError(DurationBox) ||
               Validation.GetHasError(LoadBox))
            {
                MessageBox.Show("Исправь ошибки в полях (текст ошибки написан красным под полем)!", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (TypeBox.SelectedItem is ComboBoxItem selectedItem)
            {
                _workout.Type = selectedItem.Content.ToString();
            }

            if (!_isEdit)
            {
                MainWindow.Workouts.Add(_workout); 
            }

            MainWindow.SaveData(); 

            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow?.MainFrame.Navigate(new main());
        }
    }
}
        