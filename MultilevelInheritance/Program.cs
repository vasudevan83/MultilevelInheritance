
// What is the Multilevel Inheritance
// When one class inherited from another class and that another class also inherited from the derived class is  
// called Multilevel Inheritance.

// For example a child inherit from a parent and then parent inherits from grantparent.

using System;
using System.Runtime.InteropServices;
namespace MultilevelInheritance
{
    // This is the base class
    class Animal
    {
        public void Eat() {
            Console.WriteLine("Animal can Eat");
      }
    }

    // This is the derived class
    class Dog : Animal
    {
        public void Walk()
        {
            Console.WriteLine("Dog can Walk");
        }
    }

    // Derive class from Dog but indirectly from Animal
    class Puppy : Dog
    {
        public void Beep()
        {
            Console.WriteLine("Puppy can Beep");
        }
    }

    class Program
    {
        static void Main()
        {
            Puppy objPuppy = new Puppy();
            objPuppy.Eat();
            objPuppy.Beep();
            objPuppy.Walk();
        }
    }

}

