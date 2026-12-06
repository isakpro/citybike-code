namespace CityBike.Core;

public record ReceiptRequest(
    string? CustomerName,
    int Seconds,
    int BikeId,
    CustomerType CustomerType,
    string? Email,
    bool SendEmail);
