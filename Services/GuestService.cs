using control_work_20_11_2026.models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace control_work_20_11_2026.Services
{
    public interface IGuestService
    {
        /// <summary>
        /// Метод регистрации гостя
        /// </summary>
        /// <param name="guest"></param>
        public void AddGuest(Guest guest);

        /// <summary>
        /// Метод повышения уровня гостя
        /// </summary>
        /// <param name="name"></param>
        public void UpgradeGuest(string name, string email);
    }
    public class GuestService : IGuestService
    {
        private List<Guest> guests = new List<Guest>();

        public void AddGuest(Guest guest)
        {
            if (guest != null)
            {
                guests.Add(guest);
                Console.WriteLine($"Гость {guest.Name} зарегистрирован");
            }
            else
            {
                Console.WriteLine("Ошибка регистрации гостя.");
            }
        }

        public void UpgradeGuest(string name, string email)
        {
            foreach (Guest guest in guests)
            {
                if (name == guest.Name && email == guest.Email)
                {
                    guest.UpgradeLoyaltyLevel();
                    break;
                }
            }
        }
    }
}
