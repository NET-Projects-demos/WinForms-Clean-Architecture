using ApplicationBusines;
using ApplicationBusines.DTOs;
using ApplicationBusines.Interfaces;
using Entities;
using Repository.AdditionalDataClass;

namespace WinFormsCourse
{
    public partial class FormNewEditBeer : Form
    {
        private readonly IRepository<Brand> _repository;
        private readonly AddBeer<BeerAdditionalData> _addBeer;
        private readonly EditBeer<BeerAdditionalData> _editBeer;


        private  BeerDTO _beer;
        public BeerDTO Beer
        {
            set { _beer = value; }
        }
        public FormNewEditBeer(IRepository<Brand> repository, 
                 AddBeer<BeerAdditionalData> addBeer, 
                 EditBeer<BeerAdditionalData> editBeer)
        {
            InitializeComponent();
            _repository = repository;
            _addBeer = addBeer;
            _editBeer = editBeer;
        }

        private async void FormNewEditBeer_Load(object sender, EventArgs e)
        {
            await ChargeData();

            if (_beer != null)
            {
                SetInfo();
            }
        }

        private async Task ChargeData()
        {
            cboBrand.DataSource = await _repository.GetAllAsync();
            cboBrand.DisplayMember = "Name";
            cboBrand.ValueMember = "Id";
            if (cboBrand.Items.Count > 0)
            {
                cboBrand.SelectedIndex = 0;
            }
        }

        public void SetInfo()
        {
            Text = "Editar cerveza";
            txtName.Text = _beer.Name;
            cboBrand.SelectedValue = _beer.BrandId;
            txtAlcohol.Text = _beer.Alcohol.ToString();
            txtDescripcion.Text = _beer?.Description;
            txtPrecio.Value = _beer!.Precio;
        }

        private void txtAlcohol_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }

            var textbox = (sender as TextBox);
            if (e.KeyChar == '.' && textbox!.Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_beer == null)
                {
                    await Add();
                } else
                {
                    await Edit();
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private async Task Add()
        {
            string name = txtName.Text.Trim();
            int idBrand = int.Parse(cboBrand.SelectedValue!.ToString()!);
            decimal alcohol = decimal.Parse(txtAlcohol.Text.Trim().ToString());
            string description = txtDescripcion.Text.Trim();
            decimal price = txtPrecio.Value;

            await _addBeer.ExecuteAsync(new BeerDTO(){
                Name = name,
                BrandId = idBrand,
                Alcohol = alcohol,
                Description = description,
                Precio = price,
            });

            this.Close();
        }

        private async Task Edit()
        {
            string name = txtName.Text.Trim();
            int idBrand = int.Parse(cboBrand.SelectedValue!.ToString()!);
            decimal alcohol = decimal.Parse(txtAlcohol.Text.Trim().ToString());
            string description = txtDescripcion.Text.Trim();
            decimal price = txtPrecio.Value;

            await _editBeer.ExecuteAsync(new BeerDTO()
            {
                Id = _beer.Id,
                Name = name,
                BrandId = idBrand,
                Alcohol = alcohol,
                Description = description,
                Precio = price
            });

            this.Close();
        }
    }
}
