using control_work_20_11_2026.models;
using System;
using System.Collections.Generic;
using System.Text;

namespace control_work_20_11_2026.Services
{
    /// <summary>
    /// Интерфейс IRoomService
    /// </summary>
    public interface IRoomService
    {
        /// <summary>
        /// Метод добавление комнаты
        /// </summary>
        /// <param name="room"></param>
        public void AddRoom(Room room);
        
        /// <summary>
        /// Метод удаления комнаты
        /// </summary>
        /// <param name="room"></param>
        public void RemoveRoom(Room room);


        /// <summary>
        /// Метод получения свободных комнат
        /// </summary>
        /// <returns></returns>
        public void PrintAvailableRooms();
       
    }
    /// <summary>
    /// Класс RoomService (логика работы с room)
    /// </summary>
    public class RoomService: IRoomService
    {
        // Поля
        private List<Room> rooms = new List<Room>();

        public void AddRoom(Room room)
        {
            if (room != null)
            {
                rooms.Add(room);
            }
            else
            {
                Console.WriteLine("Ошибка добавления комнаты.");
            }
        }

        public void RemoveRoom(Room room)
        {
            if (room != null && rooms.Contains(room))
            {
                rooms.Remove(room);
            }
            else
            {
                Console.WriteLine("Ошибка удаления комнаты.");
            }
        }

        public void PrintAvailableRooms()
        {
            Console.WriteLine("===== СВОБОДНЫЕ НОМЕРА =====");
            foreach (Room room in rooms)
            {
                if (room.IsAvailable)
                {
                    Console.WriteLine(room.ToString());
                }
            }

        }
    }
}
