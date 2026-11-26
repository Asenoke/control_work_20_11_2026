using control_work_20_11_2026.models;
using control_work_20_11_2026.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace control_work_20_11_2026
{
    public class HotelSystem
    {
        // Поля
        private readonly IBookingService bookingService;
        private readonly IGuestService guestService;
        private readonly IRoomService roomService;

        // Конструктор
        public HotelSystem(
            IBookingService bookingService,
            IGuestService guestService,
            IRoomService roomService)
        {
            this.bookingService = bookingService;
            this.guestService = guestService;
            this.roomService = roomService;
        }

        // Гости

        public void AddGuest(Guest guest)
        {
            guestService.AddGuest(guest);
        }

        public void UpgradeGuest(string name)
        {
            guestService.UpgradeGuest(name);
        }

        // Номера 

        public void AddRoom(Room room)
        {
            roomService.AddRoom(room);
        }

        public void RemoveRoom(Room room)
        {
            roomService.RemoveRoom(room);
        }

        public void PrintAvailableRooms()
        {
            roomService.PrintAvailableRooms();
        }


        // Брони

        public void CreateBooking(Guest guest, Room room, DateTime checkIn, DateTime checkOut, Promo? promo)
        {
            bookingService.CreateBooking(guest, room, checkIn, checkOut, promo);
        }

        public void CancelBooking(int id)
        {
            bookingService.CancelBooking(id);
        }

        public void PrintAllBookings()
        {
            bookingService.PrintAllBookings();
        }
    }
}
