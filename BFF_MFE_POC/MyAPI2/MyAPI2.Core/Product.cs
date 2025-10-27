using Newtonsoft.Json;
namespace MyAPI2.Core
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; } = 0;
        public int Price { get; set; } = 0;
        public DateTime ExpiryDate { get; set; }

        public List<Product> GetSampleProducts()
        {
            var products = JsonConvert.DeserializeObject<List<Product>>(File.ReadAllText($"{Environment.CurrentDirectory}/data/sample-data.json"));
            return products;
        }
    }
}
