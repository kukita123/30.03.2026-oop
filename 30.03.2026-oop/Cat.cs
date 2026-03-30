using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _30._03._2026_oop
{
    class Cat
    {
        public string name;
        public string color;
        public int age;

        public Cat()
        {
            this.name = "Maca";
            this.color = "White";
            //this.age = 0;
        }
        public Cat(string name, string color, int age)
        {
            this.name = name;
            this.color = color;
            this.age = age;
        }
        public void Miau()
        {
            Console.WriteLine("Cat {0} says Miaaaaauuuuuuu!",this.name);
        }
        public void Murr()
        {
            Console.WriteLine("Cat {0} says Muurrrrr!!", this.name);
        }
        public void Display()
        {
            Console.WriteLine("Cat's name: {0}", this.name);
            Console.WriteLine("Cat's color: {0}", this.color);
            Console.WriteLine("Cat's age: {0}", this.age);
        }
    }
}
