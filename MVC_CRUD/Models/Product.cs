

using System.ComponentModel.DataAnnotations;

namespace MVC_CRUD.Models
{
    public class Product
    {
         public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Brand { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string Description { get; set; }

        public int Stock { get; set; }


        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
