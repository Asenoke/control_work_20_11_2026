using control_work_20_11_2026.models;
using control_work_20_11_2026.Services;

namespace control_work_20_11_2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IBookingService bookingService = new BookingService();
            IGuestService guestService = new GuestService();
            IRoomService roomService = new RoomService();

            HotelSystem hotel = new HotelSystem(bookingService, guestService, roomService);

            Guest guest = new Guest("Иванов И.И.", "+7 900 000-00-00", "ivanov@mail.ru", 1);
            Room room = new Room("101", RoomType.Lux, 5000m, true);

            hotel.AddGuest(guest);
            hotel.AddRoom(room);
            hotel.PrintAvailableRooms();

            DateTime checkIn = new DateTime(2026, 12, 1);
            DateTime checkOut = new DateTime(2026, 12, 10);
            Promo? promo = Promo.WELCOME10;

            hotel.CreateBooking(guest, room, checkIn, checkOut, promo);

            hotel.PrintAllBookings();
            hotel.CancelBooking(1);
            hotel.PrintAllBookings();
        }
    }
}
