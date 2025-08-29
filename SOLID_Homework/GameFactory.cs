using SOLID_Homework.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Homework
{
    // <summary>
    /// Отвечает ТОЛЬКО за создание и конфигурацию объектов
    /// Принцип инверсии зависимостей: управляет зависимостями между абстракциями
    /// Принцип открытости и закрытости
    /// Класс можно расширять новыми методами создания игр
    /// Тем не менее, он закрыт для модификации существующих методов
    /// </summary>
    public class GameFactory
    {
        public static IGame CreateStandardGame()
        {
            IUserInterface userInterface = new ConsoleUserInterface();
            IInputValidator validator = new InputValidator();
            IRandomNumberGenerator numberGenerator = new RandomNumberGenerator();

            return new NumberGuessingGame(userInterface, validator, numberGenerator);
        }

        public static IGame CreateGameWithHints()
        {
            IUserInterface userInterface = new ConsoleUserInterface();
            IInputValidator validator = new InputValidator();
            IRandomNumberGenerator numberGenerator = new RandomNumberGenerator();

            return new NumberGuessingGameWithHints(userInterface, validator, numberGenerator);
        }
    }

}
