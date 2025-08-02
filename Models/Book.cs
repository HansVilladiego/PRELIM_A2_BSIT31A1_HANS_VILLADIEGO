namespace PRELIM_A2_BSIT31A1_HANS_VILLADIEGO.Models
{
    public class Book
    {
        public string? Title { get; set; }
        public Author? Author { get; set; }
        public DateTime DatelastReturned { get; set; }
        public User Borrowedby { get; set; }
        public bool isAvailable => Borrowedby == null;

    }

    public enum Genre
    {
        Fiction,
        NonFiction,
        Science,
        History,
        Fantasy,
        Mystery,
        Romance,
        Action,
        Thriller,
        Horror,
        Biography,
        Poetry,
        Children
    }
}
