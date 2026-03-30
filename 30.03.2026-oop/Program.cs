using System;

namespace _30._03._2026_oop
{
    /*
     Да се създаде клас, който описва котки със следните характеристики: име, цвят, възраст (години). 
    Когато се ражда коте, което е представител на този клас, то обикновено се казва Маца, бяло е на цвят 
    и е на нула години. Има възможност при раждането да дадем желано от нас име и цвят на котката. 
    Има и възможност да променяме кое да е от тези свойства на някоя котка впоследствие, 
    както и да научаваме нейното име, цвят или години (чрез извеждане на екрана). 
    Нека всяка котка има следните поведения: може да мяука (извежда се подходящ надпис на екрана, 
    например „Котката Маца каза мяу”) и може да мърка. Създайте група от 3 котки от класа Cat, 
    като поне една е със свойствата по подразбиране. На останалите променяйте името, цвета или възрастта. 
    Накарайте всички котки да мъркат. После ги накарайте да мяукат. Попитайте стопанина да ви каже името, 
    цвета и възрастта на третата котка.
     */
    class Program
    {
        static void Main(string[] args)
        {
            Cat cat1 = new Cat();
            Cat cat2 = new Cat();
            Console.WriteLine(cat2.age);
            cat2.name = "Kircho";
            cat2.color = "Red";
            cat2.age = 10;
            Console.WriteLine(cat1.name);
            Console.WriteLine(cat2.age);
            Cat cat3 = new Cat("Pisko", "Black", 2);
            Console.WriteLine(cat3.name);
            cat2.Miau();
            cat3.Murr();
            cat1.Display();

            //triangles:
            Triangle t1 = new Triangle();
            t1.Print();
            Triangle t2 = new Triangle(-2, -3, -202);
            Triangle t3 = new Triangle(3, 4, 5, "red");
            Console.WriteLine(t1.Area());
            Console.WriteLine(t2.Area());
            Console.WriteLine(t3.Area());
        }
    }
}
