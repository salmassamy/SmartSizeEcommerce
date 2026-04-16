namespace SmartSize.Ecommerce.API.Models
{
    public class SizeMap
    {
        public int Id { get; set; }
        public string? SizeName { get; set; }

      
        public double MinHeight { get; set; }
        public double MaxHeight { get; set; }
        public double MinWeight { get; set; }
        public double MaxWeight { get; set; }

        public string ModelImageUrl { get; set; }
    }
}