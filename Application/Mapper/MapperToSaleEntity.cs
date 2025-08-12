using ApplicationBusines.DTOs;
using ApplicationBusines.Interfaces;
using Entities;

namespace ApplicationBusines.Mapper
{
    public class MapperToSaleEntity : IMapper<SaleDTO, Sale>
    {
        public Sale Map(SaleDTO saleDTO)
        {
            var concepts = new List<Concept>();

            foreach (var item in saleDTO!.Concepts!)
            {
                concepts.Add(new Concept(item.Quantity, item.IdBeer, item.UnitePrice));
            }

            return new Sale(DateTime.Now,concepts);
        }
    }
}
