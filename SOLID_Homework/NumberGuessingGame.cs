using SOLID_Homework.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Homework
{
    /// <summary>
    /// Принцип единой ответственности: отвечает ТОЛЬКО за логику игры
    /// Принцип открытости/закрытости: Расширяет базовый класс, добавляя специфическую логику
    /// Принцип подстановки Лисков: может быть заменен любой другой реализацией BaseGuessingGame
    /// </summary>
    public class NumberGuessingGame : BaseGuessingGame
    {
        private readonly IRandomNumberGenerator numberGenerator;

        public NumberGuessingGame(
            IUserInterface userInterface,
            IInputValidator validator,
            IRandomNumberGenerator numberGenerator)
            : base(userInterface, validator)
        {
            // Принцип инверсии зависимостей: зависит от абстракции, а не от конкретной реализации
            this.numberGenerator = numberGenerator ?? throw new ArgumentNullException(nameof(numberGenerator));
        }

        public override void StartGame()
        {
            userInterface.ShowMessage("Игра Угадай число");

            var (min, max, maxAttempts) = GetGameSettings();

            int secretNumber = numberGenerator.GenerateNumber(min, max);
            int attempts = 0;
            bool isGuessed = false;

            userInterface.ShowMessage($"Я загадал число от {min} до {max}. У вас {maxAttempts} попыток!");

            while (attempts < maxAttempts && !isGuessed)
            {
                attempts++;
                userInterface.ShowMessage($"Попытка {attempts} из {maxAttempts}");

                int guess = userInterface.GetIntegerInput("Ваше число: ");

                if (!validator.IsNumberInRange(guess, min, max))
                {
                    userInterface.ShowMessage($"Число должно быть в диапазоне от {min} до {max}!");
                    attempts--; // Не засчитываем неверный ввод
                    continue;
                }

                if (guess == secretNumber)
                {
                    isGuessed = true;
                    userInterface.ShowMessage($"Поздравляю!!111 Вы угадали число {secretNumber} за {attempts} попыток!");
                }
                else if (guess < secretNumber)
                {
                    userInterface.ShowMessage("Загаданное число больше!");
                }
                else
                {
                    userInterface.ShowMessage("Загаданное число меньше!");
                }
            }

            if (!isGuessed)
            {
                userInterface.ShowMessage($"Операция по отгадыванию числа полностью провалилась, полностью! Загаданное число было: {secretNumber}");
            }
        }
    }
}
