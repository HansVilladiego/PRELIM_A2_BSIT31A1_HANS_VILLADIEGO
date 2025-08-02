namespace PRELIM_A2_BSIT31A1_HANS_VILLADIEGO.Models
{
    public class User
    {
        public string Name { get; set; }
        public List<Book> BorrowedBooks { get; set; } = new List<Book>();
    }
}
