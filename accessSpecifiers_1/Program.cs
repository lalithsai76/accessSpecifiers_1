using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace accessSpecifiers_1
{
    /*Access modifiers:-
     *this are used to define the scope of the type(class and interface) as well as the scope of their members(veribles,properties and methods).
     *TYPES:-
     *Private 
     *Public
     *Protected
     *Internal
     *Protected Internal
     *>classes,structs,enums,delegates are called types.this can access all 5 access modifiers.
     *>variables,properties,constructors,methods are called type members. but this can access only 2(internal,public)access modifiers.
     *>By default every member of a class is private.
     *>we cannot decleare private,protected,protected internal class.that means we cannot keep private,protected,protected internal keyword to the class.
     *Public:
     *its is accessiable from anywhere.
     *Private:
     *the method is all access with in the class it was defined.(only within the class)
     *protected:
     *members declared as protected in class are always accessiable with in the child class.(within the class and within the child classes)
     *Internal:
     *if you declere a member or a class as a internal it is accessiable only with in the project.
     *Protected internal:
     *it is a combination of protected and internal. simply we can say protected or internal any of this two are accessible then protected internal is also accessible.  
     */
    class custmor
    {
        public int id;
        public int age;
        public int Id
        {
            set { id = value; }
            get { return id; }
        }
        public int Age
        {
            set { age= value; }
            get { return age; }
        }
        public void display()
        {
            Console.WriteLine("id is: "+Id);
            Console.WriteLine("age is: "+Age);

        }
    }
    class custmor1
    {
        private int id;
        private int age;
        public int Id
        {
            set { id = value; }
            get { return id; }
        }
        public int Age
        {
            set { age = value; }
            get { return age; }
        }
        public void display()
        {
            Console.WriteLine("id is: " + Id);
            Console.WriteLine("age is: " + Age);

        }
    }
    class parent
    {
        protected int id = 10;
    }
    class child:parent
    {
        public void display()
        {
            child obj = new child();
            obj.id = 20;
            Console.WriteLine(obj.id);
            Console.WriteLine(this.id);
        }
    }
    public class all
    {
        // case1:Consuming members of a class from same class
        private void step1()
        {
            Console.WriteLine("private method");
        }
        protected void step2()
        {
            Console.WriteLine("protected method");
        }
        internal void step3()
        {
            Console.WriteLine("internal method");
        }
        protected internal void step4()
        {
            Console.WriteLine("protected internal method");
        }
        public void step5()
        {
            Console.WriteLine("public method");
        }
        public void display()
        {
            all ob = new all();
            ob.step1();ob.step2();ob.step3();
            ob.step4();ob.step5();
        }
    }
    public class Program
    {
       
        static void Main(string[] args)
        {
            //custmor obj= new custmor();
            //obj.id = 10;
            //obj.age = 20;
            //obj.display();
            //custmor1 obj1= new custmor1();
            //obj1.Id = 50;
            //obj1.Age = 70;
            //obj1.display();
            child obj=new child();
            obj.display();
            all ob = new all();
            ob.display();
           
        }
    }
}
