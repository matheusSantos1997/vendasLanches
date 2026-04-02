using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using vendasLanches.Domain.Models;
using vendasLanches.Infrastructure.Data.Context;

namespace vendasLanches.Infrastructure.Data.Cart
{
    public class PurchaseCart(
        AppDbContext context
    )
    {
        private readonly AppDbContext _context = context;

        public string? PurchaseCartId { get; set; }

        public List<PurchaseCartItem> PurchaseCartItems { get; set; } = [];

        public static PurchaseCart GetCart(IServiceProvider services)
        {
            // define a sessao
            ISession session = services.GetRequiredService<IHttpContextAccessor>().HttpContext.Session;

            //obtem um serviço do tipo do nosso contexto
            var context = services.GetService<AppDbContext>();

            // obtem ou gera o Id do Carrinho
            string cartId = session.GetString("cartId") ?? Guid.NewGuid().ToString();

            session.SetString("cartId", cartId);
            
            // retorna o carrinho com o contexto  e o Id atribuido ou obtido
            return new PurchaseCart(context!)
            {
                PurchaseCartId = cartId
            };
        }

        public async Task AddToCart(Snack snack)
        {
            var purchaseCartItem = _context.PurchaseCartItems.SingleOrDefault(
                s => s.Snack!.Id == snack.Id &&
                s.PurchaseCartId == PurchaseCartId
            );

            if (purchaseCartItem == null)
            {
                purchaseCartItem = new PurchaseCartItem
                {
                    PurchaseCartId = PurchaseCartId,
                    Snack = snack,
                    Quantity = 1
                };

                _context.PurchaseCartItems.Add(purchaseCartItem);
            }
            else
            {
                purchaseCartItem.Quantity++;
            }
            await _context.SaveChangesAsync();
        }

        public async Task<int> RemoveToCart(Snack snack)
        {
            var purchaseCartItem = _context.PurchaseCartItems.SingleOrDefault(
                s => s.Snack!.Id == snack.Id && 
                s.PurchaseCartId == PurchaseCartId);

            int localQuantity = 0;

            if(purchaseCartItem != null)
            {
                if(purchaseCartItem.Quantity > 1)
                {
                    purchaseCartItem.Quantity --;
                    localQuantity = purchaseCartItem.Quantity ?? 0;
                }
                else
                {
                    _context.PurchaseCartItems.Remove(purchaseCartItem);
                }
            }

            await _context.SaveChangesAsync();

            return localQuantity;
        }

        public async Task ClearCart()
        {
            var cartItems = _context.PurchaseCartItems.Where(cart => cart.PurchaseCartId == PurchaseCartId);

            _context.PurchaseCartItems.RemoveRange(cartItems);

            await _context.SaveChangesAsync();
        }

    }
}