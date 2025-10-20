using Library_System.العمليات_على_الموظفين;
using Library_System.كلاسات_المكتبة;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_System.كلاسات_الاشخاص_بالكتبة
{
    internal class Admin :   Person  
    {
        public override void PrintPowers( string NameManager) // طباعة صلاحيات المدير
        {
            Console.WriteLine("Welcome, Manager " + NameManager);
            Console.WriteLine("Select from your list \n");

            Console.WriteLine("1)  Add Employee");
            Console.WriteLine("2)  Delete Employee");
            Console.WriteLine("3)  Show All Employyes");
            Console.WriteLine("4)  Search to Employee");
            Console.WriteLine("5)  Add Book");
            Console.WriteLine("6)  Delete Book");
            Console.WriteLine("7)  Update Book");
            Console.WriteLine("8)  Show All Books");            // عرض كل الكتب
            Console.WriteLine("9)  Search Book");
            Console.WriteLine("10) Return or Metaphor");        // إستعارة أو ارجاع كتاب
            Console.WriteLine("11) Calculation of fines");      //  حساب الغرامات
            Console.WriteLine("12) Exit");

            OptionsMenu();
        }

        Operations_Employees operations_E = new Operations_Employees();
        Library library = new Library();

        // تنفيذ الأمر المختار
        private void OptionsMenu()
        {


            string Choose = Console.ReadLine();

            switch (Choose)
            {
                case "1":
                    operations_E.AddEmployee();                // اضافة موظف
                    PrintPowers("");
                    break;

                case "2":
                   operations_E.DeleteIDEmployee();           // حذف موظف
                    PrintPowers("");
                    break;

                case "3":
                    operations_E.ShowAll_Employee();           // عرض كل الموظفين
                    PrintPowers("");
                    break;

                case "4":
                    operations_E.SerchEmployee();             // البحث عن موظف
                    PrintPowers("");
                    break;

                case "5":
                    library.AddBook();                        // إضافة كتاب
                    PrintPowers("");
                    break;

                case "6":
                    library.DeleteBook();                     // حذف كتب
                    PrintPowers("");
                    break;

                case "7":
                    library.UpdateBook();                     //إضافة كتب
                    PrintPowers("");
                    break;

                case "8":
                    library.ShowAllBooks();                   //عرض كل الكتب
                    PrintPowers("");
                    break;

                case "9":
                    library.SearchBook();                    // البحث عن كتاب
                    PrintPowers("");
                    break;

                case "10":
                    Metaphor_Reference metaphor_Reference = new Metaphor_Reference();
                    metaphor_Reference.Return_Metaphor() ;           // ارجاع و استعارة كتاب
                    break;

                case "11":
                    Penalties.CalculateFines();           // حساب الغرامة 
                    PrintPowers("");
                    break;

                case "12":
                    Environment.Exit(0);
                    break;

                default:
                    Console.WriteLine(" Your choice is wrong, please try again please \n ");
                    break;
            }
        }



         
         





    }
}
