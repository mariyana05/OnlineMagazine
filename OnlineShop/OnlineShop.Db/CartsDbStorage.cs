using Microsoft.EntityFrameworkCore;
using OnlineShop.Db.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlineShop.Db
{
    public class CartsDbStorage : ICartsStorage
    {
        private readonly DatabaseContext _databaseContext;
        public CartsDbStorage(DatabaseContext databaseContext)
        {
            _databaseContext = databaseContext;
        }
        public Cart GetById(string userId)
        {
            return _databaseContext.Carts
                 .Include(x => x.Items)
                 .ThenInclude(x => x.Product)
                 .FirstOrDefault(cart => cart.UserId == userId);
        }
        public void Add(Product product, string userId)
        {
            var cartExists = GetById(userId);
            if (cartExists == null)
            {
                var newCart = new Cart()
                {
                    UserId = userId,
                    Items = new List<CartItem>()
                    {
                        new CartItem()
                        {
                            Product = product,
                            Quantity = 1
                        }
                    }
                };
                _databaseContext.Carts.Add(newCart);
            }
            else
            {
                var cartItem = _databaseContext.CartItems.FirstOrDefault(item => item.Product.Id == product.Id);
                if (cartItem != null)
                {
                    cartItem.Quantity += 1;
                }
                else
                {
                    cartExists.Items.Add(new CartItem
                    {
                        Product = product,
                        Quantity = 1
                    });
                }

            }
            _databaseContext.SaveChanges();
        }
        public void Reduce(int productId, string userId)
        {
            var cartExists = GetById(userId);
            var cartItem = cartExists.Items.FirstOrDefault(item => item.Product.Id == productId);
            cartItem.Quantity -= 1;
            if (cartItem.Quantity <= 0)
            {
                cartExists.Items.Remove(cartItem);
            }
            _databaseContext.SaveChanges();
        }
        public void Clear(string userId)
        {
            //var allCarts = _databaseContext.Carts.Include(c => c.Items).ToList();

            //foreach (var cart in allCarts)
            //{
            //    // Удаляем все связанные элементы корзин
            //    _databaseContext.CartItems.RemoveRange(cart.Items);

            //    // Удаляем саму корзину
            //    _databaseContext.Carts.Remove(cart);
            //}

            //_databaseContext.SaveChanges();


            var cartExists = GetById(userId);
            if (cartExists != null)
            {
                _databaseContext.CartItems.RemoveRange(cartExists.Items);
                _databaseContext.Carts.Remove(cartExists);
                _databaseContext.SaveChanges();
            }
        }

    }
}
