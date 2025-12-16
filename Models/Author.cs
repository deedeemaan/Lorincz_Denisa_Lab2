
namespace Lorincz_Denisa_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public ICollection<Book>? Books { get; set; }

        public static implicit operator Author(string v)
        {
            throw new NotImplementedException();
        }
    }
}
