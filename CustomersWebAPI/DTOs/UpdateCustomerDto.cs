namespace CustomersWebAPI.DTOs
{
    public sealed record UpdateCustomerDto(
        Guid Id,
        string Name,
        string Address);
   
}
