using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketBookinUI.Models
{
    [Table("Details")]
    public class CartDetails
    {
        public int Id { get; set; }

        [Required]
        public int ShoppingCartId { get; set; }

        [Required]
        public int BookId { get; set; }
        [Required]

        public int Quantity { get; set; }

        [Required]
        public Book Book { get; set; }
        public ShoppingCart ShoppingCart{ get; set; }
    }
}
