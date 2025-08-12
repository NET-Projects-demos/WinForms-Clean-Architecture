using ApplicationBusines;
using ApplicationBusines.DTOs;
using ApplicationBusines.Interfaces;
using Entities;
using Repository.AdditionalDataClass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsCourse
{
    public partial class FormNewSale : Form
    {
        private readonly IRepositoryAdditionalData<Beer, BeerAdditionalData> _beerRepository;
        private readonly CreateSale _createSale;
        public FormNewSale(IRepositoryAdditionalData<Beer, BeerAdditionalData> beerRepository,
                            CreateSale createSale)
        {
            InitializeComponent();
            _beerRepository = beerRepository;
            _createSale = createSale;
        }

        private async void FormNewSale_Load(object sender, EventArgs e)
        {
            await ChargeData();
        }

        private async Task ChargeData()
        {
            CboBeer.DataSource = await _beerRepository.GetAllAsync();
            CboBeer.DisplayMember = "Name";
            CboBeer.ValueMember = "Id";
            if (CboBeer.Items.Count > 0)
            {
                CboBeer.SelectedIndex = 0;
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            decimal unitePrice = ((Beer)CboBeer.SelectedItem!).Precio;
            int idBeer = ((Beer)CboBeer.SelectedItem).Id;
            string name = ((Beer)CboBeer.SelectedItem).Name!;
            int quantity = int.Parse(txtQuantity.Value.ToString());

            dtgBeer.Rows.Add(idBeer, quantity, name, unitePrice, unitePrice * quantity);
            txtQuantity.Value = 1;
            if (CboBeer.Items.Count > 0)
            {
                CboBeer.SelectedIndex = 0;
            }
            CboBeer.Focus();
            GetTotal();
        }

        private async void btnGenerarVenta_Click(object sender, EventArgs e)
        {
            try
            {
                var saleDTO = new SaleDTO();
                saleDTO.Concepts = new List<ConceptDTO>();

                foreach (DataGridViewRow row in dtgBeer.Rows)
                {
                    var conceptoDTO = new ConceptDTO()
                    {
                        IdBeer = int.Parse(row.Cells[0].Value.ToString()!),
                        UnitePrice = decimal.Parse(row.Cells[3].Value.ToString()!),
                        Quantity = int.Parse(row.Cells[1].Value.ToString()!),
                    };
                    saleDTO.Concepts.Add(conceptoDTO);
                }

                await _createSale.ExecuteAsync(saleDTO);
                this.Close();
            }
            catch (Exception ex)
            {

                MessageBox.Show("Ocurrio un error:" + ex.Message);
            }

        }

        private void GetTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dtgBeer.Rows)
            {
                total += decimal.Parse(row.Cells[4].Value.ToString()!);
            }
            lblTotal.Text = total.ToString("C");
        }
    }
}
