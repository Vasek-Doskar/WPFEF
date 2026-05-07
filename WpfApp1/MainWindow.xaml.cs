using Microsoft.EntityFrameworkCore;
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
        public MainWindow()
        {
            InitializeComponent();
            using (var context = new MyContext())
            {
                WriteDbContent(context);
            }
        }

        private void WriteDbContent(MyContext context)
        {
            Vystup.Text = string.Empty;
            var studenti = context.Students.Include(x => x.Address).ToList();
            foreach (var student in studenti)
            {
                Vystup.Text += student.ToString() + "\n";
                Vystup.Text += student.Address.Street + "\n\n";
            }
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

            using (var context = new MyContext())
            {
                context.Students.Add(student);
                int success = context.SaveChanges();
                if (success > 0)
                {
                    MessageBox.Show("Uloženo!");
                    WriteDbContent(context);
                    ClearInputs();
                }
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
    }
}

//https://github.com/Vasek-Doskar/WPFEF