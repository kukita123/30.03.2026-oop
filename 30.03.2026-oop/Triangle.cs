using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _30._03._2026_oop
{
    class Triangle
    {
        public double a;
        public double b;
        public double c;
        public string color;

        public Triangle()
        {
            this.a = 10;
            this.b = 10;
            this.c = 10;
            this.color = "blue";
        }
        private bool IsExists(double a, double b, double c)
        {
            return a > 0 && b > 0 && c > 0 && 
                a + b > c && b + c > a && a + c > b;
        }
        public Triangle(double a, double b, double c)
            :this()
        {
            if (IsExists(a, b, c))
            {
                this.a = a;
                this.b = b;
                this.c = c;
            }
            else
            {
                Console.WriteLine("Wrong data, setting to default values");                
            }
        }       
        public Triangle(double a, double b, double c, string color)
            :this(a,b,c)
        {
            this.color = color;
        }
        public double Area()
        {
            if (IsExists(this.a, this.b, this.c))
            {
                double p = (this.a + this.b + this.c) / 2;
                return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
            }
            else
                return 0;
        }
        public void Print()
        {
            Console.WriteLine("a = {0}", this.a);
            Console.WriteLine("b = {0}", this.b);
            Console.WriteLine("c = {0}", this.c);
            Console.WriteLine("color: {0}", this.color);
        }
    }
    
}
