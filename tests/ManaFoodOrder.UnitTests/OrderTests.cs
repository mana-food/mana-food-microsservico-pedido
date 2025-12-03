using Xunit;
using ManaFoodOrder.Domain.Entities;
using ManaFoodOrder.Domain.Enums;
using System;
using System.Collections.Generic;

namespace ManaFoodOrder.UnitTests
{
    public class OrderTests
    {
        [Fact]
        public void CalculateTotal_ShouldSumProductValues()
        {
            var order = new Order
            {
                Products = new List<OrderProduct>
                {
                    new OrderProduct { Product = new Product { UnitPrice = 10 }, Quantity = 2 },
                    new OrderProduct { Product = new Product { UnitPrice = 5 }, Quantity = 1 }
                }
            };
            order.CalculateTotal();
            Assert.Equal(25, order.TotalAmount);
        }
    }
}
