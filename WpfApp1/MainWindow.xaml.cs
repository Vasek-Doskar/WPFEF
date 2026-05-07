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
        private readonly MyContext _context;
        public MainWindow()
        {
            _context = new MyContext();
        

            InitializeComponent();
            WriteDbContent(_context);
            var Vašek = _context.Students
                .Include(s =>s.Address) // include je jako by LEF JOIN
                .Where(g => g.Age > 15)
                .FirstOrDefault();

            Title = Vašek.ToString();

        }

        private void WriteDbContent(MyContext context)
        {
            var studenti = context.Students.Include(x =>x.Address).ToList();
            foreach (var student in studenti)
            {
                Vystup.Text += student.ToString() + "\n";
                Vystup.Text += student.Address.Street + "\n\n";
            }
        }

    }
}