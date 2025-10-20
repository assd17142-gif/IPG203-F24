using Library_System.كلاسات_الاشخاص_بالكتبة;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_System
{
    // كلاس الغرامات 
    static class Penalties    
    {
        public static void CalculateFines()
        {
            Console.Clear();
            Console.WriteLine("  Enter the borrowing date |  dd/mm/yyyy");   // ادخل تاريخ الاستعارة
            string StringDate = Console.ReadLine();
            DateTime Date_borrowing;
            DateTime.TryParse(StringDate.Trim(), out Date_borrowing);

            Console.WriteLine("  Enter the return date |  dd/mm/yyyy");   // ادخل تاريخ الإرجاع
            StringDate = Console.ReadLine();
            DateTime Date_return;
            DateTime.TryParse(StringDate.Trim(), out Date_return);

            // حساب الفرق بين التاريخين بشكل صحيح
            TimeSpan claculateDate = Date_return.Subtract(Date_borrowing);
            int numberDays = claculateDate.Days;

            if (numberDays <= 10)
            {
                Console.WriteLine("No fine");
            }
            else
            {
                int extraDays = numberDays - 10;
                int Fines = extraDays * 1000;
                Console.WriteLine("The fine you have to pay is = " + Fines);
            }
        }



       


    }
}
