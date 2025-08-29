using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Homework.Interfaces
{
    /// <summary>
    /// Интерфейс для валидации данных
    /// Принцип разделения интерфейса (ISP): Отдельный интерфейс только для валидации
    /// </summary>
    public interface IInputValidator
    {
        bool IsValidRange(int min, int max);
        bool IsValidAttempts(int attempts);
        bool IsNumberInRange(int number, int min, int max);
    }
}
