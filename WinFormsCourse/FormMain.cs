using ApplicationBusines.Interfaces;
using Entities;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

namespace WinFormsCourse
{
    public partial class Formmain : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IRepositorySimple<Sale> _saleRepository;

        public Formmain(IServiceProvider serviceProvider, IRepositorySimple<Sale> saleRepository)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            _saleRepository = saleRepository;
        }

        private async Task Refresh()
        {
            dtgSales.DataSource = await _saleRepository.GetAllAsync();
            dtgSales.Columns[dtgSales.Columns.Count - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void marcasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //var frm = new FormBrand();
            var frm = _serviceProvider.GetRequiredService<FormBrand>();
            frm.ShowDialog();
        }

        private void cervezasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = _serviceProvider.GetRequiredService<FormBeer>();
            frm.ShowDialog();
        }

        private async void btnNuevaVenta_Click(object sender, EventArgs e)
        {
            var frm = _serviceProvider.GetRequiredService<FormNewSale>();
            frm.ShowDialog();
            await Refresh();
        }

        private async void Formmain_Load(object sender, EventArgs e)
        {
            await Refresh();
        }
    }
}
