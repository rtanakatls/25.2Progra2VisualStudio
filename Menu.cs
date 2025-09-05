using Progra2252.CustomExceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progra2252
{
    internal class Menu
    {
        public void Execute()
        {
            bool continueFlag = true;
            while (continueFlag)
            {
                try
                {
                    Person p;
                    string name;
                    int age;
                    Console.WriteLine("Introduce el nombre de la persona:");
                    name= Console.ReadLine();
                    if(name=="")
                    {

                    }
                    Console.WriteLine("Introduce la edad de la persona:");
                    age = int.Parse(Console.ReadLine());
                    p = new Person(name,age);
                }
                catch(FormatException e) 
                {
                    Console.WriteLine(e.Message);
                    Console.WriteLine("La edad tiene que ser un número");
                }
                catch(PersonBlankNameException e) 
                {
                    Console.WriteLine(e.Message);
                    Console.WriteLine("El nombre tiene que tener al menos un caracter");
                }
                catch(NotValidAgeException e) 
                {
                    Console.WriteLine(e.Message);
                    Console.WriteLine("La edad tiene que ser un número y mayor o igual a 0");
                }
                catch(Exception e) 
                {
                    Console.WriteLine(e.Message);
                    Console.WriteLine("Ha ocurrido un error inesperado");
                }
            }
        }
    }
}
