using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ProductDemoAPI
{
    public class Product
	{
		[JsonPropertyName("id")]
		public int Id { get; set; }

        [JsonPropertyName("name")]
        [Required]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        [Required]
        public string Description { get; set; }

        [JsonPropertyName("catagory")]
        [Required]
        public string Catagory { get; set; }

        [JsonPropertyName("price")]
        [Required]
        public double Price { get; set; }
	}
}

