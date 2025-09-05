using Progra2252.CustomExceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progra2252
{
    internal class Person
    {
        private string name;
        private int age;

        public string Name { get { return name; } }
        public int Age { get { return age; } }

        public Person(string name, int age)
        {
            if (name == "")
            {
                throw new PersonBlankNameException();
            }
            if (age < 0)
            {
                throw new NotValidAgeException();
            }
            this.name = name;
        }
    }
}
