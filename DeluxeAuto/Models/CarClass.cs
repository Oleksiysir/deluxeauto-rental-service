using System.Text.Json.Serialization;

namespace DeluxeAuto.Models
{
    public class CarClass
    {
        public int CarClassId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        [JsonIgnore]
        public List<Car>? Cars { get; set; }
    }
}
