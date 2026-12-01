using System;
using System.IO;
using Zoo_forvaltningssystem.Src.Util;
using MySql.Data.MySqlClient;

using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Zoo_forvaltningssystem
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        MySqlConnection? database;

        public MainWindow()
        {
            InitializeComponent();
            Title = "Zoo Forvaltning";

            this.ApplyBackdrop();
            configureWindow();
            
            database = Database.Connect();
            if (database == null) { return; }

            Zoo_forvaltningssystem.Src.Util.MenuItems.InitializeAnimals(database, SelectAnimalBox);

            for (int i = 0; i < Zoo_forvaltningssystem.Src.Util.MenuItems.animalTypes.Length; i++)
            {
                SelectAnimalTypeBox.Items.Add(Zoo_forvaltningssystem.Src.Util.MenuItems.animalTypes[i]);
            }
        }

        private void configureWindow()
        {
            AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "Assets", "Icon.ico"));

            if (AppWindow.Presenter is OverlappedPresenter presenter)
            {
                presenter.IsResizable = false;
                presenter.IsMaximizable = false;
            }

            WindowPositioning.ResizeAndCenter(AppWindow, 440, 416);
        }

        private bool ValidateAnimalValues()
        {
            if (CreateAnimalName.Text.Length < 3) return false;
            if (CreateAnimalSound.Text.Length < 3) return false;
            if (SelectAnimalTypeBox.SelectedItem == null) return false;

            return true;
        }

        private void RegisterAnimalButton_Click(object sender, RoutedEventArgs e)
        {
            RegisterAnimalButton.Visibility = Visibility.Collapsed;
            SelectAnimalLabel.Visibility = Visibility.Collapsed;
            SelectAnimalBox.Visibility = Visibility.Collapsed;
            DeleteAnimalButton.Visibility = Visibility.Collapsed;
            SelectAnimalLabel.Visibility = Visibility.Collapsed;
            CreateAnimalName.Visibility = Visibility.Visible;
            SelectAnimalTypeBox.Visibility = Visibility.Visible;
            CreateAnimalSound.Visibility = Visibility.Visible;
            CreateAnimalMale.Visibility = Visibility.Visible;
            SelectAnimalTypeLabel.Visibility = Visibility.Visible;
            CreateAnimalMaleLabel.Visibility = Visibility.Visible;
        }

        private async void SelectAnimalBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox combo = sender as ComboBox;
            if (combo != null)
            {
                // Access properties here
                var selectedItem = combo.SelectedItem;
                if (selectedItem != null)
                {
                    var animalDetails = MenuItems.GetAnimal(database, combo);

                    DeleteAnimalButton.Visibility = Visibility.Visible;

                    DisplayAnimalSound.Visibility = Visibility.Visible;
                    DisplayAnimalSound.Text = animalDetails?.Sound ?? string.Empty;

                    DisplayAnimalGender.Visibility = Visibility.Visible;
                    DisplayAnimalGender.Text = animalDetails?.IsMale == true ? "Han" : "Hun";
                }
            }
        }

        private void CreateAnimalName_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null)
            {
                if (ValidateAnimalValues())
                {
                    CreateAnimal.Visibility = Visibility.Visible;
                }
                else
                {
                    CreateAnimal.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void CreateAnimalSound_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null)
            {
                if (ValidateAnimalValues())
                {
                    CreateAnimal.Visibility = Visibility.Visible;
                }
                else
                {
                    CreateAnimal.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void CreateAnimalMale_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox combo = sender as CheckBox;
            if (combo != null)
            {
                // Access properties here
                var isMale = combo.IsChecked;
                
                if (ValidateAnimalValues())
                {
                    CreateAnimal.Visibility = Visibility.Visible;
                } else
                {
                    CreateAnimal.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void SelectAnimalTypeBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox combo = sender as ComboBox;
            if (combo != null)
            {
                // Access properties here
                var selectedItem = combo.SelectedItem;
                if (selectedItem != null)
                {
                    if (ValidateAnimalValues())
                    {
                        CreateAnimal.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        CreateAnimal.Visibility = Visibility.Collapsed;
                    }
                }
            }
        }

        private void CreateAnimalWithInfo_Click(object sender, RoutedEventArgs e)
        {
            if (database == null || SelectAnimalTypeBox.SelectedValue is not string animalType)
            {
                return;
            }

            MenuItems.AddAnimal(
                database,
                SelectAnimalBox,
                animalType,
                CreateAnimalName.Text,
                CreateAnimalMale.IsChecked == true,
                CreateAnimalSound.Text);

            RegisterAnimalButton.Visibility = Visibility.Visible;
            SelectAnimalLabel.Visibility = Visibility.Visible;
            SelectAnimalBox.Visibility = Visibility.Visible;
            DeleteAnimalButton.Visibility = Visibility.Collapsed;
            SelectAnimalLabel.Visibility = Visibility.Visible;
            CreateAnimalName.Visibility = Visibility.Collapsed;
            SelectAnimalTypeBox.Visibility = Visibility.Collapsed;
            CreateAnimalSound.Visibility = Visibility.Collapsed;
            CreateAnimalMale.Visibility = Visibility.Collapsed;
            SelectAnimalTypeLabel.Visibility = Visibility.Collapsed;
            CreateAnimalMaleLabel.Visibility = Visibility.Collapsed;

            CreateAnimalName.Text = "";
            CreateAnimalSound.Text = "";
            CreateAnimalMale.IsChecked = false;
            SelectAnimalTypeBox.SelectedIndex = -1;
        }

        private async void DeleteAnimalButton_Click(object sender, RoutedEventArgs e)
        {
            ComboBox combo = SelectAnimalBox;
            if (combo != null)
            {
                var selectedItem = combo.SelectedItem;
                if (selectedItem != null)
                {
                    MenuItems.DeleteAnimal(database, combo);

                    DeleteAnimalButton.Visibility = Visibility.Collapsed;
                    DisplayAnimalSound.Visibility = Visibility.Collapsed;
                    DisplayAnimalGender.Visibility = Visibility.Collapsed;
                }
            }
        }
    }
}
