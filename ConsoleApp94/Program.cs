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
      static student()
       {
            collegename = "cdc";

       }
        public student(int stdid ,string sname,int sage)
        {
           studentid = stdid;
            name=sname;
            age = sage;
        }
        
        public void s1()
        {
       
            
                Console.WriteLine("student id is" + studentid);
                Console.WriteLine("student name is" + name);
                Console.WriteLine("student age is" + age);
                Console.WriteLine("college name is " + collegename);
            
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
                student obj = new student(sid, name, age);
                obj.s1();
            }

           
     
           
            

        }
    }
}
