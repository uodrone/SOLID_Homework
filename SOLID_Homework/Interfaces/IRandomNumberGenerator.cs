using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Homework.Interfaces
{
    /// <summary>
    /// Интерфейс для генерации случайных чисел
    /// Принцип разделения интерфейса (ISP): Содержит только метод для генерации чисел
    /// </summary>
    public interface IRandomNumberGenerator
    {
        int GenerateNumber(int min, int max);
    }
}
