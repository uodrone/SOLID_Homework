using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Homework.Interfaces
{
    /// <summary>
    /// Базовый интерфейс для игровой логики
    /// Определяет контракт для всех типов игр
    /// </summary>
    public interface IGame
    {
        void StartGame();
    }
}
