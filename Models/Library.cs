namespace PRELIM_A2_BSIT31A1_HANS_VILLADIEGO.Models
{
    public class Library
    {
        public List<Book> Books { get; set; } = new List<Book>();
        public List<Author> Authors { get; set; } = new List<Author>();
        public List<User> Users { get; set; } = new List<User>();
    }
}
