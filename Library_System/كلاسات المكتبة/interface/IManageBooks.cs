using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_System
{

    //  عمليات إدارة الكتب
    internal interface IManageBooks 
    {
        void AddBook(  );

        void DeleteBook();
        
         
        void UpdateBook( );

        void ShowAllBooks();

        void SearchBook();  // بحث عن كتاب
       
    }
}
