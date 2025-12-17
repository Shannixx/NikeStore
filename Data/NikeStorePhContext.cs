using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NikeStorePh.Model;

namespace NikeStorePh.Data
{
    public class NikeStorePhContext : DbContext
    {
        public NikeStorePhContext (DbContextOptions<NikeStorePhContext> options)
            : base(options)
        {
        }

        public DbSet<NikeStorePh.Model.Product> Product { get; set; } = default!;
    }
}
