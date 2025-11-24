
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace staticclass_sled_class
{
     class HELPER
    {
        public  static void print()
        {
            Console.WriteLine( "hello i am helper");
        }
    }
  sealed  class CAR
    {
        public string name { get; set; }
        public int age { get; set; }
    }
    //sealed CLASS NOT CAN ANY CLASS INHERIT FORM THIS CLASS
    //class BWM : CAR
    //{

    //}
}
