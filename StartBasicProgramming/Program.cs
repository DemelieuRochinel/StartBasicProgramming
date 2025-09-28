using System;
using System.Collections.Concurrent;

namespace StartBasicProgramming
{

    public class Person
    {
        public int Age;
    }


    partial class Program
    {

        public static void Main(string[] args)
        {
;
            //this is a reference type
            var person = new Person() { Age = 20 };
            MakeOld(person);
            Console.WriteLine(person.Age);
           

        }
        public static void MakeOld(Person person)
        {
            person.Age += 10;
        }





    }

}