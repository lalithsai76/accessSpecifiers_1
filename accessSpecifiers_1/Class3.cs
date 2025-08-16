using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace accessSpecifiers_1
{
    //case3:Consuming members of a class from non-child class of same project
    internal class Class3
    {
        static void Main()
        {
            all o=new all();
            o.step3();o.step4();o.step5();
        }
    }
}
