using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stroki
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name;
            Console.WriteLine("Укажите Ваше Имя: ");
            name = Console.ReadLine();
            string zodiacSign;
            Console.WriteLine("Укажите Ваш знак Зодиака: ");
            zodiacSign = Console.ReadLine();
            string workPlace;
            Console.WriteLine("Укажите Ваше место работы: ");
            workPlace = Console.ReadLine();
            Console.WriteLine($"Ваша биография: [Вас зовут: {name}, Ваш знак Зодиака: {zodiacSign}, Вы работаете в/на: {workPlace}]");

        }
    }
}

