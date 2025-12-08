using microservices.Entities;
using static microservices.Dtos;

namespace microservices
{
    public static class Extensions
    {
        public static ItemDto AsDto(this Item item)
        {
            return new ItemDto(item.Id, item.Name,item.Description,item.Price, item.CreatedDate);
        }
    }
}
