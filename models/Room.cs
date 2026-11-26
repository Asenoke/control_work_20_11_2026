using System;
using System.Collections.Generic;
using System.Text;

namespace control_work_20_11_2026.models
{
    /// <summary>
    /// Класс комнаты (data class)
    /// </summary>
    public class Room
    {
        // Поля
        public string Number { get; private set; }
        public RoomType Type { get; private set; }
        public decimal Price { get; private set; }
        public bool IsAvailable { get; private set; }


        /// <summary>
        /// Конструктор
        /// </summary>
        /// <param name="roomNumber">Номер комнаты</param>
        /// <param name="roomType">Тип комнаты</param>
        /// <param name="roomPrice">Цена</param>
        /// <param name="isAvailable">Статус (свободна или нет)</param>
        public Room(string roomNumber, RoomType roomType, decimal roomPrice, bool isAvailable)
        {
            Number = roomNumber;
            Type = roomType;
            Price = roomPrice;
            IsAvailable = isAvailable;
        }

        /// <summary>
        /// Метод ToString (переопределён для вывода в консоль)
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"{Number} | {Type} | {Price}";
        }

        /// <summary>
        /// Метод изменения статуса доступности комнаты)
        /// </summary>
        /// <param name="available"></param>
        public void SetAvailable(bool available)
        {
            IsAvailable = available;
        }
    }
}
