using vendasLanches.Domain.Models.Generics;

namespace vendasLanches.Domain.Models
{
    public class Category : BaseModel
    {
        public string? CategoryName { get; set; }

        public string? Description { get; set; }

        public virtual IList<Snack> Snacks { get; set;} = [];
    }
}