public class RoomTypeHomeVM
{
    public int RoomTypeId { get; set; }
    public string TypeName { get; set; }
    public string Description { get; set; }
    public int Capacity { get; set; }
    public decimal BasePrice { get; set; }
    public string BedType { get; set; }
    public int RoomSize { get; set; }

    public string? PrimaryImageUrl { get; set; }
}
