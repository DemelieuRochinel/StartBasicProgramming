namespace StartBasicProgramming
{
    partial class Program
    {
        public class Person
        {
            internal int Age;

            public string? Name { get; set; }
            public string? Name2 { get; set; }

            public void Intro()
            {
                Console.WriteLine("My name is " + Name+ " " + Name2);
            }
        }
        



    }

}