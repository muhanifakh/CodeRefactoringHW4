namespace AutoServiceApp.Models;

public class Customer : BaseEntity, IExportable
{
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string Address { get; set; } = "";
    [System.Text.Json.Serialization.JsonIgnore]
    public List<Car> Cars { get; set; } = new();
    public string LastPaymentMethod { get; set; } = "cash";

    public string Export() => $"{Name};{Phone};{Email};{Address}";
    public string FirstCarOwnerPhone() => Cars.Count > 0 ? Cars[0].Owner?.Phone ?? "" : "";
    public override string ToString() => string.IsNullOrWhiteSpace(Phone) ? Name : $"{Name} ({Phone})";
}