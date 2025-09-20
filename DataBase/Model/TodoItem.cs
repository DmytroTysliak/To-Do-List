using SQLite;

namespace DataBase.Model
{
    public class TodoItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Title { get; set; }

        public bool IsCompleted { get; set; }

        public DateTime DateCreated { get; set; }

        public TodoItem()
        {
            DateCreated = DateTime.Now;
        }
    }
}
