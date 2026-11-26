using System;
using System.Collections.Generic;
using System.Text;

namespace control_work_20_11_2026.models
{
    /// <summary>
    /// Класс Гость (data class)
    /// </summary>
    public class Guest
    {
        // Поля
        public string Name { get; private set; }
        public string Phone { get; private set; }
        public string Email { get; private set; }
        public int LoyaltyLevel { get; private set; }

        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="name">Имя</param>
        /// <param name="phone">Телефон</param>
        /// <param name="email">Почта</param>
        /// <param name="loyaltyLevel"></param>
        public Guest(string name, string phone, string email, int loyaltyLevel)
        {
            Name = name;
            Phone = phone;
            Email = email;
            LoyaltyLevel = loyaltyLevel;
        }

        /// <summary>
        /// Метод повышения уровня лояльности гостя
        /// </summary>
        public void UpgradeLoyaltyLevel()
        {
            if (LoyaltyLevel < 3)
            {
                LoyaltyLevel++;
            } 
        }
    }
}
