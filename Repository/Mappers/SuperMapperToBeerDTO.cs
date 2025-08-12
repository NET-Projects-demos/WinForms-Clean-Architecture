using ApplicationBusines.DTOs;
using ApplicationBusines.Interfaces;
using Entities;
using Repository.AdditionalDataClass;

namespace Repository.Mappers
{
    public class SuperMapperToBeerDTO : ISuperMapper<Beer, BeerAdditionalData, BeerDTO>
    {
        public BeerDTO Map(Beer input1, BeerAdditionalData input2)
        {
            return new BeerDTO
            {
                Id = input1.Id,
                Name = input1.Name,
                BrandId = input1.BrandId,
                Alcohol = input1.Alcohol,
                Description = input2.Description,
                Precio = input1.Precio,
            };
        }
    }
}
