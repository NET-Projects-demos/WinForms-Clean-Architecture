using ApplicationBusines;
using ApplicationBusines.Interfaces;
using Entities;
using Microsoft.Extensions.DependencyInjection;
using Repository.AdditionalDataClass;
using Repository.QueryObject;
using System.Threading.Tasks;

namespace WinFormsCourse
{
    public partial class FormBeer : Form
    {
        private readonly IRepositoryAdditionalData<Beer, BeerAdditionalData> _repository;
        private readonly IServiceProvider _serviceProvider;
        private GetBeerById<BeerAdditionalData> _getBeerById;
        private readonly BeerWithBrandQuery _query;

        public FormBeer(IRepositoryAdditionalData<Beer, BeerAdditionalData> repository, 
                        IServiceProvider serviceProvider,
                        GetBeerById<BeerAdditionalData> getBeerById,
                        BeerWithBrandQuery query)
        {
            InitializeComponent();
            _repository = repository;
            _serviceProvider = serviceProvider;
            _getBeerById = getBeerById;
            _query = query;
        }

        private async Task Refresh()
        {
            var brands = await _query.GetAsync();
            dtgBeer.DataSource = brands;
        }

        private async void FormBeer_Load(object sender, EventArgs e)
        {
            await Refresh();
            AddColumns();
        }

        private void AddColumns()
        {
            DataGridViewButtonColumn editButtonColumn = new DataGridViewButtonColumn();
            editButtonColumn.Name = "EditButton";
            editButtonColumn.HeaderText = string.Empty;
            editButtonColumn.Text = "Editar";
            editButtonColumn.UseColumnTextForButtonValue = true;
            editButtonColumn.DefaultCellStyle.BackColor = Color.LightGray;
            dtgBeer.Columns.Add(editButtonColumn);

            DataGridViewButtonColumn deleteButtonColumn = new DataGridViewButtonColumn();
            deleteButtonColumn.Name = "DeleteButton";
            deleteButtonColumn.HeaderText = string.Empty;
            deleteButtonColumn.Text = "Eliminar";
            deleteButtonColumn.UseColumnTextForButtonValue = true;
            deleteButtonColumn.DefaultCellStyle.BackColor = Color.Red;
            dtgBeer.Columns.Add(deleteButtonColumn);
        }

        private async void dtgBeer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(dtgBeer.Rows[e.RowIndex].Cells["Id"].Value);

            if (dtgBeer.Columns[e.ColumnIndex].Name == "EditButton")
            {
                var frm = _serviceProvider.GetRequiredService<FormNewEditBeer>();
                var beerDTO = await _getBeerById.ExecuteAsync(id);
                frm.Beer = beerDTO;
                frm.ShowDialog();
                await Refresh();
            }
            else if (dtgBeer.Columns[e.ColumnIndex].Name == "DeleteButton")
            {
                var confirm = MessageBox.Show("¿Seguro de eliminar la cerveza?",
                                "Confirm Delete", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    await _repository.DeleteAsync(id);
                    await Refresh();

                }
            }
        }

        private async void btnNuevaCerveza_Click(object sender, EventArgs e)
        {
            var frm = _serviceProvider.GetRequiredService<FormNewEditBeer>();
            frm.ShowDialog();
            await Refresh();
        }
    }
}
