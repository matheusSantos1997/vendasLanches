using vendasLanches.Domain.Models.Generics;

namespace vendasLanches.Domain.Models
{
    public class Snack : BaseModel
    {
         public string? SnackName { get; set; }

         public string? ShortDescription { get; set; }

         public string? DetailedDescription { get; set; }

         public decimal Price { get; set; }

         public string? ImageURL { get; set; }

         public string? ImageThumbnailUrl { get; set; }
        
        public bool? IsFavoriteSnack { get; set; }
        
        public bool? InStock { get; set; }

        public long? CategoryId { get; set; }

        public virtual Category? Category { get; set; }
        
    }
}