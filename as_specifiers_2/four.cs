using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace as_specifiers_2
{
    //case4:Consuming members of a class from child class of different project
    class four :accessSpecifiers_1.all
    {
        static void Main(string[] args)
        {
            four ob = new four();
            ob.step2();ob.step4();ob.step5();
            
        }
    }
}
