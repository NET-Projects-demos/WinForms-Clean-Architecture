using ApplicationBusines.Interfaces;
using Data;
using Entities;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Repository
{
    public class SaleRepository : IRepositorySimple<Sale>
    {
        private readonly AppDbContext _dbContext;

        public SaleRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(Sale item)
        {
            var saleModel = new SaleModel();
            saleModel.Total = item.Total;
            saleModel.CreationDate = item.Date;
            saleModel.Concepts = item.Concepts.Select(c=> new ConceptModel
            {
                UnitePrice = c.UnitPrice,
                IdBeer = c.IdBeer,
                Quantity = c.Quantity,
            }).ToList();

            await _dbContext.Sales.AddAsync(saleModel);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Sale>> GetAllAsync()
            => await _dbContext.Sales
                    .Select(s => new Sale(s.Id, s.CreationDate,
                                    _dbContext.Concepts
                                        .Where(c => c.IdSale == s.Id)
                                        .Select(c => new Concept(c.Quantity, c.IdBeer, c.UnitePrice))
                        .ToList())
                    ).ToListAsync();
                    
    }
}
