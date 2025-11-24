using nhom6.Models;

namespace nhom6.ViewModels
{
    public class SearchResultsViewModel
    {
        public BookingSearchViewModel Search { get; set; }
        public List<RoomType> RoomTypes { get; set; }
    }
}
