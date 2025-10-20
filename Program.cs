using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace methodClassAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // instantiate the class
            mathClass mathClass = new mathClass();
            // call the method in the class, passing in two numbers
            mathClass.mathOperation(7, 23);
            // call the method in the class, passing in two numbers by name
            mathClass.mathOperation(numOne: 2, numTwo: 14);
        }
    }
}
