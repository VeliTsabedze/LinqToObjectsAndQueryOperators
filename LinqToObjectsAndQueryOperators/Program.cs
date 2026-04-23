using System.ComponentModel;

namespace LinqToObjectsAndQueryOperators
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UniversityManager umn = new UniversityManager();
            
            umn.MalesStudents();
            umn.FemalesStudents();

            Console.ReadKey();

        }

    }

    class UniversityManager
    {
        public List<University> universities;
        public List<Student> students;

        //constructor
        public UniversityManager()
        {
            universities = new List<University>();
            students = new List<Student>();


            // Adding Universities
            universities.Add(new University { Id = 1, Name = "UJ" });
            universities.Add(new University { Id = 2, Name = "Wits" });

            //Adding Students
            students.Add(new Student { Id = 1, Name = "Veli", Gender = "male", Age = 17, UniversityId = 1 });
            students.Add(new Student { Id = 2, Name = "Khanya", Gender = "male", Age = 20, UniversityId = 2 });
            students.Add(new Student { Id = 3, Name = "Bakho", Gender = "female", Age = 23, UniversityId = 1 });
            students.Add(new Student { Id = 4, Name = "Bongiswa", Gender = "male", Age = 25, UniversityId = 2 });
            students.Add(new Student { Id = 5, Name = "Miracle", Gender = "female", Age = 19, UniversityId = 1 });
        }

        public void MalesStudents()
        {
            IEnumerable<Student> maleStudents = from student in students where student.Gender== "male" select student;
            Console.WriteLine( "Male students : ");

            foreach (Student student in maleStudents)
            {
               student.Print(); 
            }
        }

        public void FemalesStudents()
        {
            IEnumerable<Student> femaleStudents = from student in students where student.Gender == "female" select student;
            Console.WriteLine("female students : ");

            foreach (Student student in femaleStudents)
            {
                student.Print();
            }
        }
    }

    
        public class University
        {
            public int Id { get; set; }
            public string Name { get; set; }

            void Print()
            {
                Console.WriteLine("University {0} with Id {1}", Name, Id);
            }
        }
        class Student
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Gender { get; set; }
            public int Age { get; set; }

            public int UniversityId { get; set; }

            public void Print()
            {
                Console.WriteLine("Student {0} with Id {1}, Gender {2} "+
                    "and Age {3} from University with the Id {4}",Name,Id,Gender,Age,UniversityId);
            }
        }
}
