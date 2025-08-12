using ApplicationBusines.Interfaces;
using Entities;

namespace ApplicationBusines
{
    public class EditBrand
    {
        private readonly IRepository<Brand> _repository;

        public EditBrand(IRepository<Brand> repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(Brand brand)
        {
            if (string.IsNullOrEmpty(brand.Name)) {
                throw new Exception("El nombre de la marca es obligatorio");
            }

            if (await _repository.GetByIdAsync(brand.Id) == null)
            {
                throw new Exception("Marca no existente");
            }

            await _repository.EditAsync(brand);
        }
    }
}
