using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketBookinUI.Models
{
    [Table("Gener")]
    public class Gener
    {
            public int ID { get; set; }

            [Required]
            [MaxLength(40)]

            public int GenerName { get; set; }
            public List <Book> Books;

        }
    }

