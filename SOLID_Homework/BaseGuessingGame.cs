using SOLID_Homework.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Homework
{
    /// <summary>
    /// Абстрактный базовый класс
    /// Принцип открытости/закрытости (OCP)
    /// закрыт для модификации: базовая логика (получение настроек) не изменяется
    /// открыт для расширения: можно добавлять новые типы игр через наследование
    /// LSP: Базовый класс для демонстрации принципа подстановки Барбары Лисков
    /// </summary>
    public abstract class BaseGuessingGame : IGame
    {
        protected readonly IUserInterface userInterface;
        protected readonly IInputValidator validator;

        protected BaseGuessingGame(IUserInterface userInterface, IInputValidator validator)
        {
            // Принцип инверсии зависимостей (DIP)
            // Класс зависит от абстракций (интерфейсов), а не от конкретных реализаций
            this.userInterface = userInterface ?? throw new ArgumentNullException(nameof(userInterface));
            this.validator = validator ?? throw new ArgumentNullException(nameof(validator));
        }

        public abstract void StartGame();

        // Общая логика для получения настроек игры
        protected virtual (int min, int max, int attempts) GetGameSettings()
        {
            int min, max, attempts;

            do
            {
                min = userInterface.GetIntegerInput("Введите минимальное число диапазона: ");
                max = userInterface.GetIntegerInput("Введите максимальное число диапазона: ");

                if (!validator.IsValidRange(min, max))
                {
                    userInterface.ShowMessage("Ошибка: максимальное число должно быть больше минимального!");
                }
            } while (!validator.IsValidRange(min, max));

            do
            {
                attempts = userInterface.GetIntegerInput("Введите количество попыток: ");

                if (!validator.IsValidAttempts(attempts))
                {
                    userInterface.ShowMessage("Ошибка: количество попыток должно быть больше 0!");
                }
            } while (!validator.IsValidAttempts(attempts));

            return (min, max, attempts);
        }
    }
}
