using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace methodClassAssignment
{
    public class mathClass
    {
        // declare class
        // declare method with public (visible to rest of program) and void so it doesn't return anything, with two optional variables with names
        public void mathOperation(int numOne = 5, int numTwo = 15)
        {
            // calculate final number
            int finalNum = numOne * numTwo;
            // write number to console and end method
            Console.WriteLine(finalNum);
        }
    }
}
