using System;

namespace Practical_01
{
    public class Program
    {
        static void Main(string[] args)
        {
            student s = new student();

            s.Student();
            s.FeesEligible();     
            s.Dispalydata();    
        }

        public class student
        {
            public int Grno;
            public int Enno;
            public string name;
            public string course;
            public int semester;

            public string gender;
            public string mobile;
            public string city;

            private int fees;
            private int scholarship = 7000;
            private string eligible;

            public void Student()
            {
                Console.Clear();

                Console.WriteLine("=========================================================");
                Console.WriteLine("             STUDENT ADMISSION Form"                      );
                Console.WriteLine("=========================================================\n");

                Console.Write("GR Number          : ");
                Grno = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enrollment Number  : ");
                Enno = Convert.ToInt32(Console.ReadLine());

                Console.Write("Student Name       : ");
                name = Console.ReadLine();

                Console.Write("Gender             : "); course = Console.ReadLine();
                gender = Console.ReadLine();

                Console.Write("Course             : ");
                course = Console.ReadLine();

                Console.Write("Semester           : ");
                semester = Convert.ToInt32(Console.ReadLine());

                Console.Write("Mobile Number      : ");
                mobile = Console.ReadLine();

                Console.Write("City               : ");
                city = Console.ReadLine();

                Console.Write("Course Fees (₹)    : ");
                fees = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("\n=========================================================");
            }

            public void FeesEligible()
            {
                if (fees <= 50000)
                {
                    eligible = "Eligible";
                    fees = fees - scholarship;
                }
                else
                {
                    eligible = "Not Eligible";
                }
            }

            public void Dispalydata()
            {
                Console.Clear();

                Console.WriteLine("=========================================================");
                Console.WriteLine("          STUDENT REGISTRATION SUCCESSFUL");
                Console.WriteLine("=========================================================\n");

                Console.WriteLine("--------------- STUDENT INFORMATION ----------------");

                Console.WriteLine("GR Number           : " + Grno);
                Console.WriteLine("Enrollment Number   : " + Enno);
                Console.WriteLine("Student Name        : " + name);
                Console.WriteLine("Gender              : " + gender);
                Console.WriteLine("Course              : " + course);
                Console.WriteLine("Semester            : " + semester);
                Console.WriteLine("Mobile Number       : " + mobile);
                Console.WriteLine("City                : " + city);

                Console.WriteLine("\n--------------- FEE DETAILS -------------------------");

                Console.WriteLine("Scholarship Status  : " + eligible);
                Console.WriteLine("Payable Fees (₹)    : " + fees);

                Console.WriteLine("\n=========================================================");
                Console.WriteLine("         THANK YOU FOR YOUR REGISTRATION");
                Console.WriteLine("=========================================================");
            }
        }
    }
}