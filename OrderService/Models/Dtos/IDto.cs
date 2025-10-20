namespace OrderService.Models.Dtos
{
    public interface IDto<TDomain, out TDto>
    {
        TDomain ToDomain();
        static abstract TDto FromDomain(TDomain domain);
    }
}
