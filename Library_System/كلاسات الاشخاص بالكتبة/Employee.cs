using Library_System.كلاسات_المكتبة;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_System.كلاسات_الاشخاص_بالكتبة
{
    // صلاحيات الموظفين
    internal class Employee : Admin
    {      
        public override void PrintPowers(string NameEmployee) // طباعة الصلاحيات
        {
            Console.WriteLine("Welcome, Employee " + NameEmployee);
            Console.WriteLine("Select from your list \n");

            Console.WriteLine("1)  Add Book");
            Console.WriteLine("2)  Delete Book");
            Console.WriteLine("3)  Update Book");
            Console.WriteLine("4)  Search Book");
            Console.WriteLine("5)  Show All Books");
            Console.WriteLine("6)  Return or Metaphor");         // إستعارة أو ارجاع كتاب
            Console.WriteLine("7)  Calculation of fines");    //  حساب الغرامات
            Console.WriteLine("8)  Exit");    

            OptionsMenu(); 
        }
        Library library = new Library();
        // تنفيذ الأمر المختار
        private void OptionsMenu ()
        {
            

            string Choose = Console.ReadLine();

            switch (Choose)
            {
                case "1":
                    library.AddBook();                // إضافة كتاب
                    PrintPowers("");
                    break;

                case "2":
                    library.DeleteBook();             // حذف كتب
                    PrintPowers("");

                    break;

                case "3":
                    library.UpdateBook();                         //إضافة كتب
                    PrintPowers("");

                    break;

                case "4":
                    library.SearchBook();                        // البحث عن كتاب
                    PrintPowers("");

                    break;

                case "5":
                    library.ShowAllBooks();                      //عرض كل الكتب
                    PrintPowers("");

                    break;

                case "6":
                    Metaphor_Reference metaphor_Reference = new Metaphor_Reference();
                    metaphor_Reference.Return_Metaphor();           // ارجاع و استعارة كتاب
                    PrintPowers("");

                    break;

                case "7":
                    Penalties.CalculateFines();                      // حساب الغرامة 
                    PrintPowers("");

                    break;

                case "8":
                    Environment.Exit(0);
                    PrintPowers("");

                    break;

                default:
                    Console.WriteLine(" Your choice is wrong, please try again please \n ");
                    PrintPowers("");
                    break;
            }
        }





    }
}
