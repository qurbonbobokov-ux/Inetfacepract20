using System;

namespace Home
{
    public class Person
    {
        public  int _age;

        public void Greet()
        {
            Console.WriteLine("Hello!");
        }

        public void SetAge(int age)
        {
            _age = age;
        }
    }
}