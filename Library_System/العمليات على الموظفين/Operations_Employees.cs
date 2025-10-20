using Library_System.كلاسات_الاشخاص_بالكتبة;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Library_System.العمليات_على_الموظفين
{
      class Operations_Employees : InformationUsers
    {



        //اضافة موظف
        public void AddEmployee(  )
        {
            int ID = IDEmployee.Count + 1;
            IDEmployee.Add(ID);

            Console.Write("Enter Name Employee :  ");
           string Name = Console.ReadLine().Trim();
            NameEmployee.Add(Name);

            Console.Write("Enter Password Employee :  ");
            string Password = Console.ReadLine().Trim();
            PasswordsEmployee.Add(Password);

            Console.WriteLine("\n ID Employee : " + ID + "\n Name  :" + Name + "\n Password  : " + Password);

         
        }

        public void ShowAll_Employee()
        {
            for (int index =  0;  index < IDEmployee.Count; index++)
            {
                Console.WriteLine("ID Employee :" + IDEmployee[index] +
                                  "\nName : " + NameEmployee[index]);

                Console.WriteLine("\n_______________________________________________\n");
            }
        }



        // ID حذف موظف بواسطة 
        public void DeleteIDEmployee( )
        {
            Console.Clear();
            bool result = false; 

            Console.Write ("Enter ID Employee :  ");
            int  ID = int.Parse(Console.ReadLine().Trim());

            for(int index = 0; index < IDEmployee.Count; )     // البحث عن المعرف
            {
                if(ID == IDEmployee[index])
                {
                    IDEmployee.RemoveAt(index);
                    NameEmployee.RemoveAt(index);
                    PasswordsEmployee.RemoveAt(index);
                    Console.WriteLine("Deleted");
                        result = true; 
                    return;
                }
            }
            if(!result)
            {
                Console.WriteLine("The Emplotee  ID =" + ID + "  Is not found !");
            }
        }
       

        // ID البحث عن موظف بواسطة 
        public void SerchEmployee()
        {
            Console.Clear();                   
            Console.WriteLine("Search By \n");

            Console.WriteLine("1) Search by Name");
            Console.WriteLine("2) Search by ID");

            string option = Console.ReadLine().Trim();

            switch(option)
            {
                case "1":
                    SearchBy_Name();
                    break;

                case "2":
                    SearchBy_ID();
                    break;

               default:
                    Console.WriteLine(" Your choice is wrong, please try again please \n ");
                    SerchEmployee();
                    break;

            }
        }

       


        
           ///////////////////////////////////////////////////////////////////////////////////////
       


        // ID البحث بواسطة 
        private void SearchBy_ID ()
        {

            Console.Write (" Enter ID Employee :   ");
            int ID = int.Parse( Console.ReadLine().Trim() );

            bool result = false;

            for(int index = 0; index < IDEmployee.Count; index++)      // البحث عن المعرف
            {
                if(ID == IDEmployee[index])
                {
                    Console.Write (" the Employee Is  found :\n");
                    Console.WriteLine("Name = " + NameEmployee[index] + "\n ID = " + IDEmployee[index]);
                    result = true;
                    return;
                }
            }
            if (!result)
            {
                Console.WriteLine("The Employee  ID =" + ID + "  Is not found !");
            }
        }

        //البحث بواسطة الاسم
        private void SearchBy_Name()
        {

            Console.Write(" Enter ID Employee :   ");
            string Name = Console.ReadLine().Trim();

            bool result = false;

            for (int index = 0; index < IDEmployee.Count; index++)       // البحث عن الاسم
            {
                if (Name == NameEmployee[index])
                {
                    Console.Write(" the Employee Is  found :\n");
                    Console.WriteLine("Name = " + NameEmployee[index] + "\n ID = " + IDEmployee[index]);
                    result = true;
                    return;
                }
            }
            if (!result)
            {
                Console.WriteLine("The Employee  Name =" + Name + "  Is not found !");
            }
        }



    }
}
