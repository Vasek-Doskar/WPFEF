using Microsoft.EntityFrameworkCore;
using SQLitePCL;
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
using WpfApp1.Database;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MyContext context;
        public MainWindow()
        {
            context = new();
            InitializeComponent();

            LoadDBContent(context);

        }

        private void LoadDBContent(MyContext context)
        {
            Records.ItemsSource = null;
            Records.ItemsSource = context.Students.Include(s => s.Address).ToList();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string Name = ForName.Text;
            string Surname = ForSurname.Text;
            int Age = int.Parse(ForAge.Text);
            string Street = ForStreet.Text;
            int Number = int.Parse(ForNumber.Text);

            Student student = new()
            {
                Name = Name,
                Surname = Surname,
                Age = Age,
                Address = new()
                {
                    Street = Street,
                    Number = Number
                }
            };


            context.Students.Add(student);
            int success = context.SaveChanges();
            if (success > 0)
            {
                MessageBox.Show("Uloženo!");
                LoadDBContent(context);
                ClearInputs();
            }

        }

        private void ClearInputs()
        {
            ForName.Text =
            ForSurname.Text =
            ForAge.Text =
            ForStreet.Text =
            ForNumber.Text =
            string.Empty;
        }

        private void Odstranit_Click(object sender, RoutedEventArgs e)
        {
            if (Records.SelectedItem is Student selected)
            {
                context.Students.Remove(selected);
                context.SaveChanges();
                LoadDBContent(context);
            }
        }
    }
}

//https://github.com/Vasek-Doskar/WPFEF