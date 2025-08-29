using SOLID_Homework.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Homework
{
    /// <summary>
    /// Принцип подстановки Барбары Лисков (LSP), пробуем реализовать альтернативную версию игры
    /// которая может быть подставлена вместо NumberGuessingGame без нарушения работы программы
    /// Расширяет функциональность, без коверканья основного родительского класса
    /// </summary>
    public class NumberGuessingGameWithHints : BaseGuessingGame
    {
        private readonly IRandomNumberGenerator numberGenerator;

        public NumberGuessingGameWithHints(
            IUserInterface userInterface,
            IInputValidator validator,
            IRandomNumberGenerator numberGenerator)
            : base(userInterface, validator)
        {
            this.numberGenerator = numberGenerator ?? throw new ArgumentNullException(nameof(numberGenerator));
        }

        public override void StartGame()
        {
            userInterface.ShowMessage("Игра Угадай число (но с подсказочками)");

            var (min, max, maxAttempts) = GetGameSettings();

            int secretNumber = numberGenerator.GenerateNumber(min, max);
            int attempts = 0;
            bool isGuessed = false;

            userInterface.ShowMessage($"Я загадал число от {min} до {max}. У вас {maxAttempts} попыток!");

            if (secretNumber % 2 == 0)
                userInterface.ShowMessage("Подсказка: число четное");
            else
                userInterface.ShowMessage("Подсказка: число нечетное");

            while (attempts < maxAttempts && !isGuessed)
            {
                attempts++;
                userInterface.ShowMessage($"Попытка {attempts} из {maxAttempts}");

                int guess = userInterface.GetIntegerInput("Ваше число: ");

                if (!validator.IsNumberInRange(guess, min, max))
                {
                    userInterface.ShowMessage($"Число должно быть в диапазоне от {min} до {max}!");
                    attempts--;
                    continue;
                }

                if (guess == secretNumber)
                {
                    isGuessed = true;
                    userInterface.ShowMessage($"Юхуу! Вы угадали число {secretNumber} за {attempts} попыток!");
                }
                else if (guess < secretNumber)
                {
                    userInterface.ShowMessage("Загаданное число больше!");

                    if (Math.Abs(guess - secretNumber) <= 5)
                        userInterface.ShowMessage("Горячо! Близко-близко!");
                }
                else
                {
                    userInterface.ShowMessage("Загаданное число меньше!");

                    if (Math.Abs(guess - secretNumber) <= 5)
                        userInterface.ShowMessage("Горячо! Близко-близко!");
                }
            }

            if (!isGuessed)
            {
                userInterface.ShowMessage($"Операция по отгадыванию числа полностью провалилась, полностью! Загаданное число было: {secretNumber}");
            }
        }
    }
}
