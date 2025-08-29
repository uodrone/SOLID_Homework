using SOLID_Homework.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Homework
{
    public class GameLauncher
    {
        private readonly IUserInterface userInterface;

        public GameLauncher(IUserInterface userInterface)
        {
            // Принцип инверсии зависимостей: зависит от абстракции
            this.userInterface = userInterface ?? throw new ArgumentNullException(nameof(userInterface));
        }

        public void Run()
        {
            userInterface.ShowMessage("Добро пожаловать в игру 'Угадай число'!");
            userInterface.ShowMessage("Выберите режим игры:");
            userInterface.ShowMessage("1 - Обычная игра");
            userInterface.ShowMessage("2 - Игра с подсказками");

            int choice = userInterface.GetIntegerInput("Ваш выбор (1 или 2): ");

            IGame game;

            // Принцип открытости и закрытости
            // Код зОкрыт для модификации (не нужно менять для добавления новых игр)
            // Зато открыт для расширения (легко добавить case 3, 4, и тд и тп. для новых типов игр)
            // Новые игры добавляются в GameFactory без изменения этой логики
            switch (choice)
            {
                case 1:
                    game = GameFactory.CreateStandardGame();
                    break;
                case 2:
                    game = GameFactory.CreateGameWithHints();
                    break;
                default:
                    userInterface.ShowMessage("Неверный выбор, запускаем обычную игру...");
                    game = GameFactory.CreateStandardGame();
                    break;
            }

            // Принцип подстановки Барбары: можем использовать любую реализацию IGame одинаково
            game.StartGame();

            string playAgain = userInterface.GetStringInput("Хотите сыграть еще раз? (y/n): ");
            if (playAgain.ToLower() == "y" || playAgain.ToLower() == "yes" || playAgain.ToLower() == "д" || playAgain.ToLower() == "да")
            {
                Run();
            }
            else
            {
                userInterface.ShowMessage("Спасибо за игру! До свидания!");
            }
        }
    }
}
