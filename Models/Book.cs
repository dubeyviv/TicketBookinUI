using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketBookinUI.Models
{

    [Table("Book")]
    public class Book
    {

        public int  ID { get; set; }

        [Required]
        [MaxLength(40)]

        public string? BookName { get; set; }
        public double Price { get; set; }

        public string? Image { get; set; }
        [Required]

        public int GenerID { get; set; }
        public Gener Gener { get; set; }
        public List<OrderDetail> OrderDetail { get; set; }
        public List<CartDetails> CartDetail { get; set; }
    }
}
