using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp94
{
    public class student
    {
        static string collegename;
        int studentid;
        string name;
        int age;
        int s1;
        int s2;
        int s3;
      static student()
       {
            collegename = "cdc";

       }
        public student(int stdid ,string sname,int sage, int sub1,int sub2,int sub3)
        {
           studentid = stdid;
            name=sname;
            age = sage;
            s1=sub1;
            s2=sub2;
            s3=sub3;
        }
        
        public void studentt1()
        {

                 int tot = s1 + s2 + s3;
                 int avg = s1 + s2 + s3 / 100;
                Console.WriteLine("student id is" + studentid);
                Console.WriteLine("student name is" + name);
                Console.WriteLine("student age is" + age);
                Console.WriteLine("college name is " + collegename);
                Console.WriteLine("studnt marks are total"+tot);
                Console.WriteLine("avg marks" + avg);
            
        }

       

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("enter student id");
                int sid = int.Parse(Console.ReadLine());
                Console.WriteLine("enter student name");
                string name = Console.ReadLine();
                Console.WriteLine("enter s age");
                int age = int.Parse(Console.ReadLine());
                Console.WriteLine("enter fist sub marks");
                int s1=int.Parse(Console.ReadLine());
                Console.WriteLine("enter seconde sub marks");
                int s2=int.Parse(Console.ReadLine());
                Console.WriteLine("enter third subject marks");
                int s3=int.Parse(Console.ReadLine());
                student obj = new student(sid, name, age,s1,s2,s3);
                obj.studentt1();
            }

           
     
           
            

        }
    }
}
