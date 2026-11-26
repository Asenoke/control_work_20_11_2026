using System;
using System.Collections.Generic;
using System.Text;

namespace control_work_20_11_2026.Utils
{
    /// <summary>
    /// Статический класс для расчёта штрафа
    /// </summary>
    public static class FineCalculator
    {
        // Поле (коэффицент для штрафа)
        private const decimal RateFine = 0.20m;

        // Метод расчёта штрафа
        public static decimal GetFine(decimal total)
        {
            return total * RateFine;
        }
    }
}
