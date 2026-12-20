using System.ComponentModel.DataAnnotations;

namespace bookStore.Model
{
    public class Category
    {
        [Key]
        public int index { get; set; }

       
        public string Name {get;set;} = string.Empty;
        public int Order {get; set;} 
    }
}