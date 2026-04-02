using vendasLanches.Domain.Models.Generics;

namespace vendasLanches.Domain.Models
{
    public class PurchaseCartItem : BaseModel
    {
        public Snack? Snack { get; set; }

       public int? Quantity { get; set; }
       
       public string? PurchaseCartId { get; set; }
    }
}