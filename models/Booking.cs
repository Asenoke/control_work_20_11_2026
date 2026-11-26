using System;
using System.Collections.Generic;
using System.Text;

namespace control_work_20_11_2026.models
{
    /// <summary>
    /// Класс заявки бронирования (data class)
    /// </summary>
    public class Booking
    {
        // Поля
        public int Id { get; private set; }
        public Guest Guest { get; private set;  }
        public Room Room {  get; private set; }
        public DateTime CheckIn {  get; private set; }
        public DateTime CheckOut {  get; private set; }
        public decimal Total { get; private set;  }
        public BookingStatus Status {  get; private set; }

        public Booking(
            int id, 
            Guest guest, 
            Room room, 
            DateTime checkIn, 
            DateTime checkOut, 
            decimal total, 
            BookingStatus status
        ) {
            Id = id;
            Guest = guest;
            Room = room;
            CheckIn = checkIn;
            CheckOut = checkOut;
            Total = total;
            Status = status;
        }

        /// <summary>
        /// Метод изменения статуса брони
        /// </summary>
        /// <param name="status"></param>
        public bool TrySetStatus(BookingStatus newStatus)
        {
            if (Status == BookingStatus.Cancelled)
                return false;
            Status = newStatus;
            return true;
        }

        public override string ToString()
        {
            return $"{Id} | {Guest.Name} | {Room.Number} | {Status} | {Total:F2}";
        }
    }
}
