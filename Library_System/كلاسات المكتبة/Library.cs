using Library_System.كلاسات_الاشخاص_بالكتبة;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Library_System
{

    // مواد المكتبة وعملياتها 
    public class Library : IManageBooks
    {


        // عملية الحذف
        private void Delete(int Index)
        {
            IDBooks.RemoveAt(Index);
            NameBooks.RemoveAt(Index);
            InfoBooks.RemoveAt(Index);
            AuthorName.RemoveAt(Index);
            StatusBook.RemoveAt(Index);
        }


        private int _id;

        public int ID
        {
            get { return _id; }
            private set { _id = value; }
        }



        private string _NameBook; 
        public string nameBook
        {
            get { return _NameBook;  }
            set 
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentNullException(" The title should not be empty. ");
                _NameBook = value;
            }
        }

        private string _typeBook;

        public string TypeBook
        {
            get { return _typeBook; }
            set { _typeBook = value; }
        }


        private string _infoBook;

        public string InfoBook
        {
            get { return _infoBook; }
            set { _infoBook = value; }
        }



        public Library ()
        {
            // اضافة كتب 
        }

        protected List<int> IDBooks = new List<int>()          { 1 , 2 , 3 , 4 };
        protected List<string> NameBooks = new List<string>()  { "Lanuage C#" , "This Is Marketing" , "Pupple Caw" , "Permisstion Marketing" };
        protected List<string> InfoBooks = new List<string>()  {   "Language Basics C#"
                                                               , "Learn the art of marketing"
                                                               , "Mastering the understanding of marketing"
                                                               , "The Art of Selling"
                                                              };
        protected List<string> AuthorName = new List<string>() {"jehad" , "Richard Covey", "Richard Covey", "Steve Harvey" };
        // حالة الكتاب .... مستعار ام غير مستعار
        protected List<string> StatusBook = new List<string>() { "Loanword", "Not borrowed", "Not borrowed", "Not borrowed" };








         public delegate void BookAddedHandler(string bookName);

         public event BookAddedHandler OnBookAdded;




        private void ListUpdate(int indexBook)
        {
            Console.Clear();
            Console.WriteLine("What do you want to modify ? in Book " + NameBooks[indexBook] + "\n"); // ما الذي تريد تعديله 
            Console.WriteLine("1) Name Book ");
            Console.WriteLine("2) Information Book");
            Console.WriteLine("3) Author of the book ");
            Console.WriteLine("4) Status Book");
            Console.WriteLine("5) Exit");

            string Choose = Console.ReadLine();
            switch (Choose)
            {
                case "1":
                    UpdateNameBook(indexBook);            // تعديل اسم الكتاب
                    break;

                case "2":
                    UpdateInfoBook(indexBook);            // تعديل معلومات الكتاب 
                    break;

                case "3":
                    UpdateAutherBook(indexBook);          // تعديل اسم الكاتب
                    break;

                case "4":
                    UpdateStatusBook(indexBook);          // تعديل حالة الكتاب
                    break;

                case "5":
                    Environment.Exit(0);
                    break;

                default:
                    Console.WriteLine(" Your choice is wrong, please try again please \n ");
                    ListUpdate(indexBook);                  // إعادة عرض    القائمة
                    break;
            }

        }






        public  void AddBook( )
        {
            try
            {
                Console.Write ("Enter ID Book ");
                int IDBook = int.Parse(Console.ReadLine());
                Console.Write ("Enter Name Book ");
                string NameBook = Console.ReadLine().Trim();
                Console.WriteLine("Enter Information Book ");
                string InfoBook = Console.ReadLine().Trim();
                Console.WriteLine("Enter Author Name Book ");
                string authorName = Console.ReadLine().Trim();
              
                string statusBook = "Not borrowed"; // تلقائياً  سيكون الكتاب غير مستعار لانه جديد
                
                    IDBooks.Add(IDBook);
                    NameBooks.Add(NameBook);
                    InfoBooks.Add(InfoBook);
                    AuthorName.Add(authorName);
                    StatusBook.Add(statusBook);
                    Console.WriteLine("Added ");           
            }
            catch
            {
                Console.WriteLine("Input Error try Agin \n");
                AddBook();
            } 
        }

     

        public void DeleteBook()
        {
            bool result = false;
            Console.Write("\n Enter ID Book ");
            int IDbook = int.Parse(Console.ReadLine());

            for (int index = 0; index < IDBooks.Count; index++)
            {
                if(IDbook == IDBooks[index])
                {
                    result = true;
                    Delete(index);                // حذف الكتاب
                    Console.WriteLine("\n Deleted ");
                    return;
                }
            }

            if(!result)
            {
                Console.Write("The book ID = " + IDbook + "  Is not found ");
                Console.Write("try Agany ?  Yes _ No ");
                string Input = Console.ReadLine(); Input = Input.ToLower();

                if(Input == "Yes")
                {
                    DeleteBook();
                }
                else
                {
                    Environment.Exit(0);   //خروج من البرنامج
                }
            }
        }

        public void UpdateBook( )
        {
            bool result = false;
            Console.Write("\n Enter ID Book ");
            int IDbook = int.Parse(Console.ReadLine());

            for (int index = 0; index < IDBooks.Count; index++)
            {
                if (IDbook == IDBooks[index])
                {
                    result = true;
                    ListUpdate(index);        // إختيار نوع التعديل
                    return;
                }
            }

            if (!result)
            {
                Console.Write("The book ID = " + IDbook + "  Is not found ");
                Console.Write("try Agany ?  Yes _ No ");
                string Input = Console.ReadLine(); Input = Input.ToLower();

                if (Input == "Yes")
                {
                    DeleteBook();
                }
                else
                {
                    Environment.Exit(0);   //خروج من البرنامج
                }
            }
        }



    

        // تعديل اسم الكتاب    
        private void UpdateNameBook(int indexBook)
        {
            Console.Clear();
            Console.WriteLine("Enter the new Name Book [ " + NameBooks[indexBook] + " ]  ");
            NameBooks[indexBook] = Console.ReadLine();  //

            Console.WriteLine(" Added ");

        }

      



        // عرض كل الكتب
        public  void ShowAllBooks()
        {
            for   ( int index = 0; index < IDBooks.Count; index++ )
            {

                Console.WriteLine(" ID Book : " + IDBooks[index]);
                Console.WriteLine(" Name Book : " + NameBooks[index]  + "  | Author Book" + AuthorName[index]) ;
                Console.WriteLine(" Information Book : " + InfoBooks[index]);
                Console.WriteLine(" Status Book : " + StatusBook[index]);
                Console.WriteLine("\n_____________________________________________________ \n"  );
            }
           
        }

        // بحث عن كتاب
        public void SearchBook( )
        {
        
            Console.WriteLine("Enter the type of search you want ");
            Console.WriteLine("1) Search by Name  ");
            Console.WriteLine("2) Search by ID  ");
            Console.WriteLine("3) Exit  ");

            string Choose = Console.ReadLine();
            switch (Choose)
            {
                case "1":
                    SearchBookBy_Name();
                    break;

                case "2":
                    SearchBookBy_ID();
                    break;

               
                case "3":
                    Environment.Exit(0);
                    break;

                default:
                    Console.WriteLine(" Your choice is wrong, please try again please \n ");
                    SearchBook();                    // إعادة عرض    القائمة
                    break;
            }

        }



        ///////////////////////////////////////////////////////////////////////////////////////////////////////





        //    تعديل معلومات الكتاب   
        private void UpdateInfoBook(int indexBook)
        {
            Console.Clear();
            Console.WriteLine("Enter the new information Book [ " + NameBooks[indexBook] + " ]  ");
            InfoBooks[indexBook] = Console.ReadLine();  //

            Console.WriteLine(" Added ");
        }

        //    تعديل مؤلف الكتاب     
        private void UpdateAutherBook(int indexBook)
        {
            Console.Clear();
            Console.WriteLine("Enter the new information Book [ " + NameBooks[indexBook] + " ]  ");
            AuthorName[indexBook] = Console.ReadLine();    //

            Console.WriteLine(" Added ");
        }

        //    تعديل حالة الكتاب     
        private void UpdateStatusBook(int indexBook)
        {
            Console.Clear();
            Console.WriteLine("Enter the new information Book [ " + NameBooks[indexBook] + " ]  ");
            StatusBook[indexBook] = Console.ReadLine();    //

            Console.WriteLine(" Added ");
        }




        // ID البحث عن كتاب بواسطة 
        private void SearchBookBy_ID() 
        {
            bool resultSearch = false;
            Console.Write("Enter ID Book  : ");
            int ID__ = int.Parse(Console.ReadLine());

            for (int index = 0; index < IDBooks.Count; index++)
            {
                if (ID__ == IDBooks[index])
                {
                    Console.WriteLine(" ID Book : " + IDBooks[index]);
                    Console.WriteLine(" Name Book : " + NameBooks[index] + "  | Author Book" + AuthorName[index]);
                    Console.WriteLine(" Information Book : " + InfoBooks[index]);
                    Console.WriteLine(" Status Book : " + StatusBook[index]);
                    Console.WriteLine("\n_____________________________________________________ \n");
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

        // Name البحث عن كتاب بواسطة 
        private void SearchBookBy_Name()
        {
            bool resultSearch = false;
            Console.Write ("Enter Name Book  : ");
            string Name =  Console.ReadLine() ;

            for (int index = 0; index < IDBooks.Count; index++)
            {
                if (Name == NameBooks[index])
                {
                    Console.WriteLine(" ID Book : " + IDBooks[index]);
                    Console.WriteLine(" Name Book : " + NameBooks[index] + "  | Author Book" + AuthorName[index]);
                    Console.WriteLine(" Information Book : " + InfoBooks[index]);
                    Console.WriteLine(" Status Book : " + StatusBook[index]);
                    Console.WriteLine("\n_____________________________________________________ \n");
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









    }
}
