using ApplicationBusines.DTOs;
using ApplicationBusines.Interfaces;
using Entities;

namespace ApplicationBusines
{
    public class CreateSale
    {
        private IRepositorySimple<Sale> _repository;
        private readonly IMapper<SaleDTO, Sale> _mapper;

        public CreateSale(IRepositorySimple<Sale> repository, IMapper<SaleDTO, Sale> mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task ExecuteAsync(SaleDTO saleDTO)
        {
            var sale = _mapper.Map(saleDTO);
            if(sale.Concepts.Count == 0)
            {
                throw new Exception("No hay ningun concepto agregado para iniciar la venta.");
            }

            if (sale.Total <= 0)
            {
                throw new Exception("No se puede facturar una venta con valor S/0.00 en el total.");
            }

            await _repository.AddAsync(sale);
        }
    }
}
