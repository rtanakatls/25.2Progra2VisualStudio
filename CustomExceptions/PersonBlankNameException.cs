using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progra2252.CustomExceptions
{
    internal class PersonBlankNameException : Exception
    {
        public PersonBlankNameException() : base("Escribe el nombre de la persona, no puede estar vacío")
        {
        }
    }
}
