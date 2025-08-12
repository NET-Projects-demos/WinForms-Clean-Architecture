namespace Models
{
    public class BeerModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int BrandId { get; set; }
        public decimal Alcohol { get; set; }
        public decimal Precio { get; set; }
        public string? Description { get; set; }

    }
}
