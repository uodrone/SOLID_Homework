using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using SOLID_Homework.Interfaces;

namespace SOLID_Homework
{


    /// <summary>
    /// Принцип единой ответственности
    /// Каждый класс решает только одну задачу
    /// Этот отвечает только за генерацию случайных чисел
    /// </summary>
    public class RandomNumberGenerator : IRandomNumberGenerator
    {
        private readonly Random random;

        public RandomNumberGenerator()
        {
            random = new Random();
        }

        public int GenerateNumber(int min, int max)
        {
            return random.Next(min, max + 1);
        }
    }
}
