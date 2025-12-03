using System.Security.Cryptography.Xml;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Media3D;

namespace WpfApp5
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Student> students = new List<Student>();
        List<Teacher> teachers = new List<Teacher>();
        List<Course> courses = new List<Course>();
        List<Record> records = new List<Record>();
        public MainWindow()
        {
            InitializeComponent();
            InitializeData();
        }

        private void InitializeData()
        {
            //新增學生資料
            students.Add(new Student() { StudentId = "S001", StudentName = "陳小明" });
            students.Add(new Student() { StudentId = "S002", StudentName = "林小華" });
            students.Add(new Student() { StudentId = "S003", StudentName = "張大同" });
            StudentComboBox.ItemsSource = students;
            StudentComboBox.SelectedIndex = 0;

            //新增教師資料
            Teacher teacher1 = new Teacher("陳定宏");
            teacher1.TeachingCourses.Add(new Course() { CourseName = "視窗程式設計", Type = "必修", Point = 3, OpeningClass = "五專資工三甲", Tutor = teacher1 });
            teacher1.TeachingCourses.Add(new Course() { CourseName = "視窗程式設計", Type = "選修", Point = 3, OpeningClass = "四技資工二甲", Tutor = teacher1 });
            teacher1.TeachingCourses.Add(new Course() { CourseName = "資料結構", Type = "必修", Point = 3, OpeningClass = "四技資工二丙", Tutor = teacher1 });
            teachers.Add(teacher1);

            Teacher teacher2 = new Teacher("林怡君");
            teacher2.TeachingCourses.Add(new Course() { CourseName = "程式設計", Type = "必修", Point = 3, OpeningClass = "五專資工三乙", Tutor = teacher2 });
            teacher2.TeachingCourses.Add(new Course() { CourseName = "計算機程式", Type = "必修", Point = 3, OpeningClass = "四技資工一甲", Tutor = teacher2 });
            teacher2.TeachingCourses.Add(new Course() { CourseName = "數位系統導論", Type = "必修", Point = 3, OpeningClass = "四技資工一乙", Tutor = teacher2 });
            teachers.Add(teacher2);

            Teacher teacher3 = new Teacher("王美玲");
            teacher3.TeachingCourses.Add(new Course() { CourseName = "資料庫系統", Type = "必修", Point = 3, OpeningClass = "四技資工三甲", Tutor = teacher3 });
            teacher3.TeachingCourses.Add(new Course() { CourseName = "作業系統", Type = "必修", Point = 3, OpeningClass = "四技資工三乙", Tutor = teacher3 });
            teacher3.TeachingCourses.Add(new Course() { CourseName = "網路概論", Type = "選修", Point = 3, OpeningClass = "四技資工三丙", Tutor = teacher3 });
            teachers.Add(teacher3);

            TeacherTreeView.ItemsSource = teachers;

            //所有課程
            foreach (Teacher teacher in teachers)
            {
                foreach (Course course in teacher.TeachingCourses)
                {
                    courses.Add(course);
                }
            }
            CourseListBox.ItemsSource = courses;

        }
    }
}