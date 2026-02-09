using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OrderMVC.Models;

namespace OrderMVC.Data
{
    public class OrderMVCContext : DbContext
    {
        public OrderMVCContext (DbContextOptions<OrderMVCContext> options)
            : base(options)
        {
        }

        public DbSet<OrderMVC.Models.Order> Order { get; set; } = default!;
    }
}
