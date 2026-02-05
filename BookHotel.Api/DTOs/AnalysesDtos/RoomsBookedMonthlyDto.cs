
namespace BookHotelApi.DTOs
{
    public class RoomsBookedMonthlyDto
    {
        public int Year { get; set; }

        public List<RoomMonthlyDto>? RoomsMonthly { get; set; } = new List<RoomMonthlyDto>();
    }

    public class RoomMonthlyDto
    {
        public string RoomName { get; set; } = string.Empty;

        public List<MonthBookingDto> Months { get; set; } = new();
    }

    public class MonthBookingDto
    {
        public int Month { get; set; }

        public int BookedDays { get; set; }
    }

}