using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_System.كلاسات_المكتبة
{
                              // كلاس القائمة الرئيسية 
    internal class ClassMenu
    {
         
        // القائمة الرئيسية       
        public void Menu()
        {
            Console.Clear();
            Console.WriteLine("\nWelcome to the digital library");
            Console.WriteLine("Enter user type");
            Console.WriteLine("1) Manager ");
            Console.WriteLine("2) Employee");
            Console.WriteLine("3) Exite");

            choice_User(); //  التحقق من المستخدم

        }

        // تحديد الاختيار نوع المستخدم
        private  void choice_User()
        {
            string choose = Console.ReadLine();

            switch(choose)
            {
                case "1":
                    ClassLogin LoginManager = new ClassLogin();
                    LoginManager.Manager_Verification();         // التحقق من المدير
                    Menu();
                    break;

                case "2":
                    ClassLogin LoginEmployee = new ClassLogin();
                    LoginEmployee.Employee_Verification();      //  التحقق من الموظف
                    Menu();
                    break;

                case "3":
                    Environment.Exit(0);
                    Menu();
                    break;

                default:
                    Menu();
                    Console.WriteLine("\n Incorrect entry, please try again.\n");
                    break;
            }
        }




    }
}
