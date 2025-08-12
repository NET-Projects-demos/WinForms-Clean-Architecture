using ApplicationBusines.DTOs;
using ApplicationBusines.Interfaces;
using Entities;

namespace ApplicationBusines.Mapper
{
    public class MapperToBeerEntity : IMapper<BeerDTO, Beer>
    {
        public Beer Map(BeerDTO beerDTO)
        {
            return new Beer()
            {
                Id = beerDTO.Id,
                Name = beerDTO.Name!,
                Alcohol = beerDTO.Alcohol,
                BrandId = beerDTO.BrandId,
                Precio = beerDTO.Precio
            };
        }
    }
}
