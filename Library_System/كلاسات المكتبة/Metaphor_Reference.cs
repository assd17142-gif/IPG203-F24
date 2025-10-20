using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_System.كلاسات_المكتبة
{
    // كلاس عمليات 
    // الاعارة و الارجاع 
    internal class Metaphor_Reference :Library
    {


        // ارجاع واستعارة الكتاب
        private void Return_MetaphorBook(string Status)
        {
            bool resultSearch = false;
            Console.Write("Enter ID Book  : ");
            int ID = int.Parse(Console.ReadLine());

            for (int index = 0; index < IDBooks.Count; index++)
            {
                if (ID == IDBooks[index])
                {
                    StatusBook[index] = Status;
                    Console.WriteLine(" The book has been returned ");
                    resultSearch = true;
                    return;
                }
            }
            if (!resultSearch)
            {
                Console.WriteLine("The book is not Found");
                  SearchBook();
            }
        }

        // حالة الكتاب
        public void Return_Metaphor()
        {
            Console.WriteLine("Choose the book condition");
            Console.WriteLine("1) Return Book ");            // ارجاع كتاب 
            Console.WriteLine("2) Metaphor Book ");            // استعارة كتاب
            Console.WriteLine("3) Exit");
            string option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    Return_MetaphorBook("Not borrowed");   // ارجاع
                    break;

                case "2":
                    Return_MetaphorBook("Loanword");    // استعارة
                    break;

                case "3":
                    Environment.Exit(0);
                    break;

                default:

                    break;


            }

        }






    }
}
