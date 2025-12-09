using Bom.Data;
using Bom.Models;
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

namespace Bom
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private StudentDbContext db;
        public MainWindow()
        {
            InitializeComponent();
            db = new StudentDbContext();
            LoadStudents();

        }
    
        private void LoadStudents()
        {
            var students = db._student.ToList();
            StudentListBox.ItemsSource = students;


        }
        
        private void AddStudentBtn_Click(Object sender, RoutedEventArgs e)
        {
            var studentName = StudentNameTextBox.Text;

            var newStudent = new Student();

            if (string.IsNullOrWhiteSpace(studentName))
            {
                MessageBox.Show("Please enter a valid student name.");
                return;
            }

            newStudent.Name = studentName;

            db._student.Add(newStudent);
            db.SaveChanges();

            StudentNameTextBox.Clear();
            LoadStudents();
        }

        private void DeleteStudentBtn_Click(object sender, RoutedEventArgs e)
        {
            var selectedStudent = StudentListBox.SelectedItem as Student;

            if (selectedStudent != null)
            {
                db._student.Remove(selectedStudent);
                db.SaveChanges();
                LoadStudents();
            }
        }

        private void UpdateStudentBtn_Click(object sender, RoutedEventArgs e)
        {
            var selectedStudent = StudentListBox.SelectedItem as Student;
            var updatedName = StudentNameTextBox.Text;
            
            if (selectedStudent != null)
            {
                if (string.IsNullOrWhiteSpace(updatedName))
                {
                    MessageBox.Show("Please enter a valid student name.");
                    return;
                }
                
                selectedStudent.Name = updatedName;
                db._student.Update(selectedStudent);
                db.SaveChanges();
                LoadStudents();
            }
        }

        
    }
}