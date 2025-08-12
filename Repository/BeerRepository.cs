using ApplicationBusines.Interfaces;
using Data;
using Entities;
using Microsoft.EntityFrameworkCore;
using Models;
using Repository.AdditionalDataClass;

namespace Repository
{
    public class BeerRepository : IRepositoryAdditionalData<Beer, BeerAdditionalData>
    {
        private readonly AppDbContext _dbContext;

        public BeerRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(Beer item, BeerAdditionalData additionalData)
        {
            var beerModel = new BeerModel() { 
                Alcohol = item.Alcohol,
                Name = item.Name,
                BrandId = item.BrandId,
                Description = additionalData.Description,
                Precio = item.Precio,
            };

            await _dbContext.AddAsync(beerModel);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var beerModel = await _dbContext.Beers.FindAsync(id);
            _dbContext.Beers.Remove(beerModel!);
            await _dbContext.SaveChangesAsync();

        }

        public async Task EditAsync(Beer item, BeerAdditionalData beerAdditional)
        {
            var beerModel = await _dbContext.Beers.FindAsync(item.Id);

            beerModel!.Name = item.Name;
            beerModel.BrandId = item.BrandId;
            beerModel.Alcohol = item.Alcohol;
            beerModel.Precio = item.Precio;
            beerModel.Description = beerAdditional.Description;

            _dbContext.Entry(beerModel).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Beer>> GetAllAsync()
            => await _dbContext.Beers.Select(b=> new Beer
            {
                Alcohol = b.Alcohol, Name = b.Name,Id = b.Id,BrandId = b.BrandId, Precio = b.Precio
            }).ToListAsync();

        public async Task<(Beer, BeerAdditionalData)> GetByIdAsync(int id)
        {
            var beerModel = await _dbContext.Beers.FindAsync(id);

            var beer = new Beer
            {
                Id = beerModel.Id, Name = beerModel.Name, Alcohol = beerModel.Alcohol, BrandId = beerModel.BrandId, Precio = beerModel.Precio
            };

            var beerAdditionalData = new BeerAdditionalData()
            {
                Description = beerModel.Description,
            };

            return (beer, beerAdditionalData);
        }
    }
}
