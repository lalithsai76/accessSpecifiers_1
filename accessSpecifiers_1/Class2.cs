using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace accessSpecifiers_1
{
    //case2:Consuming members of a class from child class of same project
    class Class2:all
    {
        public static void Main()
        {
            Class2 obj = new Class2();
            obj.step2();obj.step3();
            obj.step4();obj.step5();
           
        }
    }
}
