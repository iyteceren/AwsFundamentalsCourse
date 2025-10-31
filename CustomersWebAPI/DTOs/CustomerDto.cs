namespace CustomersWebAPI.DTOs
{
    public sealed record CustomerDto(
        Guid Id,
        string Name,
        string Address);
   
}
