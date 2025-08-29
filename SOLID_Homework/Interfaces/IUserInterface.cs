using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Homework.Interfaces
{
    /// <summary>
    /// Интерфейс для взаимодействия с пользователем
    /// Принцип разделения интерфейса (ISP): Отдельный интерфейс только для пользовательского ввода-вывода
    /// </summary>
    public interface IUserInterface
    {
        void ShowMessage(string message);
        int GetIntegerInput(string prompt);
        string GetStringInput(string prompt);
    }
}
