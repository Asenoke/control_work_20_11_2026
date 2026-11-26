using control_work_20_11_2026.models;
using control_work_20_11_2026.Utils;
using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace control_work_20_11_2026.Services
{
    public interface IBookingService
    {
        /// <summary>
        /// Метод создания брони
        /// </summary>
        /// <param name="guest"></param>
        /// <param name="room"></param>
        /// <returns></returns>
        public void CreateBooking(Guest guest, Room room, DateTime checkIn, DateTime checkOut, Promo? promo);

        /// <summary>
        /// Метод отмены брони
        /// </summary>
        /// <param name="id"></param>
        public void CancelBooking(int id);

        /// <summary>
        /// Метод вывода списка броней
        /// </summary>
        public void PrintAllBookings();
    }
    public class BookingService : IBookingService
    {
        // Поля
        private List<Booking> bookings = new List<Booking>();

        public void CreateBooking(Guest guest, Room room, DateTime checkIn, DateTime checkOut, Promo? promo)
        {
            if (ValidateBooking(guest, room, checkIn, checkOut))
            {
                int days = (checkOut - checkIn).Days;
                decimal total = PriceCalculator.Calculate(room, days, checkIn, guest.LoyaltyLevel, promo);

                int id = bookings.Count + 1;
                bookings.Add(new Booking(id, guest, room, checkIn, checkOut, total, BookingStatus.Confirmed));

                room.SetAvailable(false);
                guest.UpgradeLoyaltyLevel();

                Console.WriteLine($"Бронирование {id} создано. Итого: {total:F2}");
            }
        }


        public void CancelBooking(int id)
        {
            Booking? result = null;
            foreach (Booking booking in bookings)
            {
                if (booking.Id == id)
                {
                    result = booking;
                    break;
                }
            }

            if (result != null && result.TrySetStatus(BookingStatus.Cancelled))
            {
                result.Room.SetAvailable(true);
                decimal fine = FineCalculator.GetFine(result.Total);
                Console.WriteLine($"Бронирование {result.Id} отменено. Штраф: {fine:F2}");
                return;
            }

            Console.WriteLine(result == null
                ? "Бронирование не найдено"
                : "Уже отменено");
        }

        public void PrintAllBookings()
        {
            Console.WriteLine("===== ВСЕ БРОНИРОВАНИЯ =====");
            foreach (Booking booking in bookings)
            {
                Console.WriteLine(booking.ToString());
            }

        }

        /// <summary>
        /// Вспомогательный метод валидации
        /// </summary>
        /// <param name="guest"></param>
        /// <param name="room"></param>
        /// <param name="checkIn"></param>
        /// <param name="checkOut"></param>
        /// <returns></returns>
        private bool ValidateBooking(Guest guest, Room room, DateTime checkIn, DateTime checkOut)
        {
            if (guest == null)
            {
                Console.WriteLine("Гость не найден");
                return false;
            }

            if (room == null)
            {
                Console.WriteLine("Номер не найден");
                return false;
            }

            if (!room.IsAvailable)
            {
                Console.WriteLine("Номер занят");
                return false;
            }

            if ((checkOut - checkIn).Days <= 0)
            {
                Console.WriteLine("Неверные даты");
                return false;
            }

            return true;
        }
    }
}
