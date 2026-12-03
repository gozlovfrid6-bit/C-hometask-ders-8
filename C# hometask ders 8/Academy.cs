using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__hometask_ders_8
{
    internal class Academy
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "";
        public List<Group> Groups { get; set; } = new List<Group>();
        public List<Teacher> Teachers { get; set; } = new List<Teacher>();
        public List<Student> Students { get; set; } = new List<Student>();

        public void CreateGroup()
        {
            Group group = new Group();

            Console.Write("Group adı: ");
            group.Name = Console.ReadLine();

            Teacher teacher = CreateTeacher();

            group.TeacherId = teacher.Id;
            teacher.GroupId = group.Id;

            Teachers.Add(teacher);
            Groups.Add(group);

            AddStudents(group);
        }

        private Teacher CreateTeacher()
        {
            Console.WriteLine("\n--- Müəllim əlavə et ---");
            Teacher teacher = new Teacher();

            Console.Write("Ad: ");
            teacher.Name = Console.ReadLine();

            Console.Write("Soyad: ");
            teacher.Surname = Console.ReadLine();

            Console.Write("Yaş: ");
            teacher.Age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Təcrübə (il): ");
            teacher.Experience = Convert.ToInt32(Console.ReadLine());

            Console.Write("İxtisas: ");
            teacher.Speciality = Console.ReadLine();

            Console.Write("Maaş: ");
            teacher.Salary = Convert.ToDouble(Console.ReadLine());

            return teacher;
        }
        private void AddStudents(Group group)
        {
            while (true)
            {
                Console.WriteLine("\n1. Yeni tələbə əlavə et");
                Console.WriteLine("0. Çıxış");
                Console.Write("Seçim: ");
                string choice = Console.ReadLine();

                if (choice == "0")
                    return;

                if (choice != "1")
                {
                    Console.WriteLine("Yanlış seçim!");
                    continue;
                }

                Student student = new Student();

                Console.Write("Ad: ");
                student.Name = Console.ReadLine();

                Console.Write("Soyad: ");
                student.Surname = Console.ReadLine();

                Console.Write("Bal: ");
                student.Score = Convert.ToInt32(Console.ReadLine());

                Console.Write("İxtisas: ");
                student.Speciality = Console.ReadLine();

                student.GroupId = group.Id;
                Students.Add(student);
                Console.WriteLine("Tələbə əlavə olundu.");
            }
        }

        public void ShowGroups()
        {
            if (Groups.Count == 0)
            {
                Console.WriteLine("Hələ group yoxdur.");
                return;
            }

            foreach (Group group in Groups)
            {
                Console.WriteLine($"\nGroup: {group.Name}");

                foreach (Teacher teacher in Teachers)
                {
                    if (teacher.Id == group.TeacherId)
                        Console.WriteLine(teacher.GetInfo());
                }

                foreach (Student student in Students)
                {
                    if (student.GroupId == group.Id)
                        Console.WriteLine(student.GetInfo());
                }
            }
        }
    }
}
