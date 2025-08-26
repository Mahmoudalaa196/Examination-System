
using System.Collections.Generic;
namespace examinaionsystem
{

        internal class Program
        {
            static void Main(string[] args)
            {
                Course c1 = new Course { Title = "C# Basics", Description = "Intro to C#", MaxDegree = 100 };


                Student s1 = new Student { ID = 1, Name = "Mahmoud", Email = "mahmoud125@gmail.com" };
                s1.EnrollInCourse(c1);

                Instructor ins1 = new Instructor { ID = 1, Name = "kareeem", Specialization = "Programming" };
                c1.Instructors.Add(ins1);


                Exam exam1 = new Exam { Title = "C# Midterm", Course = c1 };
                c1.Exams.Add(exam1);


                exam1.AddQuestion(new MultipleChoiceQuestion
                {
                    Text = "What is C#?",
                    Options = new List<string> { "Language", "Framework", "OS" },
                    CorrectAnswer = "Language",
                    Mark = 50
                });

                exam1.AddQuestion(new TrueFalseQuestion
                {
                    Text = "C# is case-sensitive?",
                    CorrectAnswer = true,
                    Mark = 50
                });


                int totalScore = 0;
                foreach (var q in exam1.Questions)
                {
                    Console.WriteLine(q.Text);

                    if (q is MultipleChoiceQuestion mcq)
                    {
                        Console.WriteLine("Options: " + string.Join(", ", mcq.Options));
                    }

                    Console.Write("mahmoud alaa : ");
                    string ans = Console.ReadLine();

                    if (q.CheckAnswer(ans))
                    {
                        totalScore += q.Mark;
                    }
                }

                s1.ExamScores[exam1] = totalScore;


                ReportGenerator.GenerateReport(s1, exam1);
            }
        }
        class Student
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }

            public List<Course> Courses { get; set; } = new List<Course>();
            public Dictionary<Exam, int> ExamScores { get; set; } = new Dictionary<Exam, int>();

            public void EnrollInCourse(Course course)
            {
                Courses.Add(course);
                course.EnrolledStudents.Add(this);
            }
        }

        class Instructor
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Specialization { get; set; }

            public List<Course> Courses { get; set; } = new List<Course>();
        }


        class Course
        {
            public string Title { get; set; }
            public string Description { get; set; }
            public int MaxDegree { get; set; }

            public List<Student> EnrolledStudents { get; set; } = new List<Student>();
            public List<Instructor> Instructors { get; set; } = new List<Instructor>();
            public List<Exam> Exams { get; set; } = new List<Exam>();
        }

        class Exam
        {
            public string Title { get; set; }
            public Course Course { get; set; }
            public List<Question> Questions { get; set; } = new List<Question>();
            public bool IsStarted { get; set; } = false;

            public void AddQuestion(Question q)
            {
                Questions.Add(q);
            }
        }


        abstract class Question
        {
            public string Text { get; set; }
            public int Mark { get; set; }

            public abstract bool CheckAnswer(string answer);
        }


        class MultipleChoiceQuestion : Question
        {
            public List<string> Options { get; set; }
            public string CorrectAnswer { get; set; }

            public override bool CheckAnswer(string answer)
            {
                return answer == CorrectAnswer;
            }
        }

        class TrueFalseQuestion : Question
        {
            public bool CorrectAnswer { get; set; }

            public override bool CheckAnswer(string answer)
            {
                return (answer.ToLower() == "true") || (answer.ToLower() == "false");
            }
        }


        class EssayQuestion : Question
        {
            public override bool CheckAnswer(string answer)
            {
                return true;
            }
        }

        class ReportGenerator
        {
            public static void GenerateReport(Student student, Exam exam)
            {
                int score = student.ExamScores.ContainsKey(exam) ? student.ExamScores[exam] : 0;

                Console.WriteLine("   ============= Exam Report==================");
                Console.WriteLine($"Exam: {exam.Title}");
                Console.WriteLine($"Student: {student.Name}");
                Console.WriteLine($"Course: {exam.Course.Title}");

                Console.WriteLine(score >= exam.Course.MaxDegree / 2 ? "Status: Pass" : "Status: Fail");
                Console.WriteLine("\n");
            }
        }
    }



