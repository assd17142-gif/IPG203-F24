using Library_System.كلاسات_الاشخاص_بالكتبة;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_System
{
    internal class ClassLogin  : InformationUsers
    {
        // التحقق من تسجيل دخول المدير
        public void Manager_Verification ()
        {
            Console.Clear();
            Console.Write("Enter your Name Manager : ");
            string Input = Console.ReadLine();           // ادخال الاسم
            Input = Input. Trim();

            bool Logen_Is_False = false;

            for (int Index = 0; Index < NameAdmins.Count; Index++)
            {
                if (Input == NameAdmins[Index]) //  التحقق من الاسم
                {
                    Console.Write("Enter your Password  : ");
                    Input = Console.ReadLine();               // ادخال كلمة السر
                    Input = Input.Trim();

                    if (Input == PasswordsAdmins[Index]) //  التحقق من كلمة السر
                    {
                        Console.WriteLine("Logged in "); // تم تسجيل الدخول
                        Logen_Is_False = true;

                        Admin AD = new Admin();
                        AD.PrintPowers(NameAdmins[Index]);              //  القائمة الخاصة
                        return;
                    }
                }
            }
            if (!Logen_Is_False) //  اذا كان الادخال خطأ
            {
                Console.WriteLine("The username or password is incorrect "); 
              
            }
        }

        // التحقق من تسجيل دخول الموظف
        public void Employee_Verification()
        {
            Console.Clear();
            Console.Write("Enter your Name Employee : ");
            string Input = Console.ReadLine();                  // ادخال الاسم
            Input = Input.Trim();

            bool Logen_Is_False = false;

            for (int Index = 0; Index < IDEmployee.Count; Index++)
            {
                if (Input == NameEmployee[Index]) //  التحقق من الاسم
                {
                    Console.Write("Enter your Password  : ");
                    Input = Console.ReadLine();             // ادخال كلمة السر
                    Input = Input.Trim();

                    if (Input == PasswordsEmployee[Index])         //  التحقق من كلمة السر
                    {
                        Console.WriteLine("Logged in ");          // تم تسجيل الدخول
                        Logen_Is_False = true;

                        Employee employee = new Employee();
                        employee.PrintPowers(NameEmployee[Index]);              //القائمة الخاصة
                        return;
                    }
                }
            }
            if (!Logen_Is_False) //  اذا كان الادخال خطأ
            {
                Console.WriteLine("The  username or password is incorrect "); // تم تسجيل الدخول
                ///////////////   إعادة القائمة
            }
        }















    }
}
