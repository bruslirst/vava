
using OVMPP.AppData;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OVMPP.Pages
{
    /// <summary>
    /// Логика взаимодействия для Spravka.xaml
    /// </summary>
    public partial class Spravka : Page
    {
        public Spravka()
        {
            InitializeComponent();
            Update();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            grup1.ItemsSource = Class1.context.menu.ToList();
            grup2.ItemsSource = Class1.context.obych.ToList();
            grup3.ItemsSource = Class1.context.pers.ToList();
            grup4.ItemsSource = Class1.context.prepodi.ToList();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditmenu(null));
        }

        private void rebut_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditmenu((sender as Button).DataContext as menu));
        }

        private void rebut1_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditobych((sender as Button).DataContext as obych));
        }

        private void rebut2_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditpers((sender as Button).DataContext as pers));
        }

        private void rebut3_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditprepodi((sender as Button).DataContext as prepodi));
        }

        private void udalit_Click(object sender, RoutedEventArgs e)
        {
            var delmenuu = grup1.SelectedItems.Cast<menu>().ToList();
            foreach (var delmenu in delmenuu)
                if (Class1.context.menu.Any(x => x.Id_menu == delmenu.Id_menu))
                {
                    MessageBox.Show("Error 404", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            if (MessageBox.Show($"Удалить {delmenuu.Count} записей", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                Class1.context.menu.RemoveRange(delmenuu);
            try
            {
                Class1.context.SaveChanges();
                grup1.ItemsSource = Class1.context.menu.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void nazad_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }

        private void AddBtn1_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditobych(null));
        }

        private void udalit1_Click(object sender, RoutedEventArgs e)
        {
            var delobychh = grup2.SelectedItems.Cast<obych>().ToList();
            foreach (var delobych in delobychh)
                if (Class1.context.obych.Any(x => x.Id_pupil == delobych.Id_pupil))
                {
                    MessageBox.Show("Error 404", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            if (MessageBox.Show($"Удалить {delobychh.Count} записей", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                Class1.context.obych.RemoveRange(delobychh);
            try
            {
                Class1.context.SaveChanges();
                grup2.ItemsSource = Class1.context.obych.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void nazad1_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }

        private void AddBtn2_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditpers(null));
        }

        private void udalit2_Click(object sender, RoutedEventArgs e)
        {
            var delperss = grup3.SelectedItems.Cast<pers>().ToList();
            foreach (var delpers in delperss)
                if (Class1.context.pers.Any(x => x.staff_id == delpers.staff_id))
                {
                    MessageBox.Show("Error 404", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            if (MessageBox.Show($"Удалить {delperss.Count} записей", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                Class1.context.pers.RemoveRange(delperss);
            try
            {
                Class1.context.SaveChanges();
                grup3.ItemsSource = Class1.context.pers.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void nazad2_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }

        private void AddBtn3_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new AddEditprepodi(null));
        }

        private void udalit3_Click(object sender, RoutedEventArgs e)
        {
            var delprepodii = grup4.SelectedItems.Cast<prepodi>().ToList();
            foreach (var delprepodi in delprepodii)
                if (Class1.context.prepodi.Any(x => x.Id_Teacher == delprepodi.Id_Teacher))
                {
                    MessageBox.Show("Error 404", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            if (MessageBox.Show($"Удалить {delprepodii.Count} записей", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                Class1.context.prepodi.RemoveRange(delprepodii);
            try
            {
                Class1.context.SaveChanges();
                grup4.ItemsSource = Class1.context.prepodi.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void nazad3_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }


        void Update()
        {
            var M = Class1.context.menu.ToList();
            var K = Class1.context.menu.ToList();

            if (Poisk.Text.Length > 0)
                M = M.Where(cx => cx.bludo.ToLower().Contains(Poisk.Text.ToLower())).ToList();
            grup1.ItemsSource = M;

        }

        private void Poisk_TextChanged(object sender, TextChangedEventArgs e)
        {
            Update();
        }
    }
}
