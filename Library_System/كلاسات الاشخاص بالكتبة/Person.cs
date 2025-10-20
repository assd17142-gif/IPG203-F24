using Library_System.كلاسات_الاشخاص_بالكتبة;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_System
{
    public abstract class Person 
    {

        public int ID { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }

        public abstract void PrintPowers(string Name);  // طباعة الصلاحيات


     }



   
}
