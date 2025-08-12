using ApplicationBusines.Interfaces;
using Entities;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

namespace WinFormsCourse
{
    public partial class FormBrand : Form
    {
        private IRepository<Brand> _repository;
        private readonly IServiceProvider _serviceProvider;
        public FormBrand(IRepository<Brand> repository, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _repository = repository;
            _serviceProvider = serviceProvider;
        }

        private async Task Refresh()
        {
            var brands = await _repository.GetAllAsync();
            dtgBrand.DataSource = brands;
        }

        private async void FormBrand_Load(object sender, EventArgs e)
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
            dtgBrand.Columns.Add(editButtonColumn);

            DataGridViewButtonColumn deleteButtonColumn = new DataGridViewButtonColumn();
            deleteButtonColumn.Name = "DeleteButton";
            deleteButtonColumn.HeaderText = string.Empty;
            deleteButtonColumn.Text = "Eliminar";
            deleteButtonColumn.UseColumnTextForButtonValue = true;
            deleteButtonColumn.DefaultCellStyle.BackColor = Color.Red;
            dtgBrand.Columns.Add(deleteButtonColumn);
        }
        private async void btnNuevaMarca_Click(object sender, EventArgs e)
        {
            var frm = _serviceProvider.GetRequiredService<FormNewEditBrand>();
            frm.ShowDialog();
            await Refresh();
        }

        private async void dtgBrand_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(dtgBrand.Rows[e.RowIndex].Cells["Id"].Value);

            if (dtgBrand.Columns[e.ColumnIndex].Name == "EditButton")
            {
                var frm = _serviceProvider.GetRequiredService<FormNewEditBrand>();
                var brand = await _repository.GetByIdAsync(id);
                frm.SetInfo(brand);
                frm.ShowDialog();
                await Refresh();
            } 
            else if (dtgBrand.Columns[e.ColumnIndex].Name == "DeleteButton")
            {
                var confirmResult =
                    MessageBox.Show("¿Seguro de eliminar?",
                                    "Confirmar eliminación",
                                    MessageBoxButtons.YesNo);
                if (confirmResult == DialogResult.Yes)
                {
                    await _repository.DeleteAsync(id);
                    await Refresh();
                }
            }
        }
    }
}
