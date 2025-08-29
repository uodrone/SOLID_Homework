using SOLID_Homework.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Homework
{
    /// <summary>
    /// Принцип единой ответственности: отвечает только за валидацию входных данных
    /// </summary>
    public class InputValidator : IInputValidator
    {
        public bool IsValidRange(int min, int max)
        {
            return max > min;
        }

        public bool IsValidAttempts(int attempts)
        {
            return attempts > 0;
        }

        public bool IsNumberInRange(int number, int min, int max)
        {
            return number >= min && number <= max;
        }
    }
}
