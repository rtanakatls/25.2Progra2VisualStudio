using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progra2252.CustomExceptions
{
    internal class NotValidAgeException : Exception
    {
        public NotValidAgeException() : base("La edad no es válida, debe ser mayor o igual a 0 años")
        {
        }
    }
}
