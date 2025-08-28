using System.ComponentModel.DataAnnotations;

namespace FirstMvc.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string OrderName { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;
    }
}
