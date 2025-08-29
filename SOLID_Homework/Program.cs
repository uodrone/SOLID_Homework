using SOLID_Homework.Interfaces;

namespace SOLID_Homework
{
    public class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                IUserInterface userInterface = new ConsoleUserInterface();
                GameLauncher launcher = new GameLauncher(userInterface);

                launcher.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
                Console.WriteLine("Нажмите любую клавишу для выхода...");
                Console.ReadKey();
            }
        }
    }
}
