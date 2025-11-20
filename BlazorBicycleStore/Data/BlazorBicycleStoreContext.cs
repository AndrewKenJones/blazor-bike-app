using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BlazorBicycleStore.Models;

namespace BlazorBicycleStore.Data
{
    public class BlazorBicycleStoreContext : DbContext
    {
        public BlazorBicycleStoreContext (DbContextOptions<BlazorBicycleStoreContext> options)
            : base(options)
        {
        }

        public DbSet<BlazorBicycleStore.Models.Bike> Bike { get; set; } = default!;
    }
}
