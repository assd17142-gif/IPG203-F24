using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_System.كلاسات_الاشخاص_بالكتبة
{
    public class Member : Person
    {
        public override void PrintPowers(string Name)
        {
            
        }



    }

    public class LibrarySystem
    {
        private List<Person> people = new List<Person>();

        public void AddMember(int id, string name, string password)
        {
            people.Add(new Member
            {
                ID = id,
                Name = name,
                Password = password
            });
        }

        public bool Login(int id, string password)
        {
            foreach (var person in people)
            {
                if (person.ID == id && person.Password == password)
                {
                    Console.WriteLine($"مرحباً {person.Name}، تم تسجيل الدخول بنجاح.");
                    return true;
                }
            }

            Console.WriteLine("فشل تسجيل الدخول. تحقق من البيانات.");
            return false;
        }

        public void ShowPowers()
        {
            foreach (var person in people)
            {
                person.PrintPowers(person.Name); // Polymorphism يظهر هنا
            }
        }
    }


}
