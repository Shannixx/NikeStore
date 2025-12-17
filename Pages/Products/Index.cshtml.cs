using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using NikeStorePh.Data;
using NikeStorePh.Model;

namespace NikeStorePh.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly NikeStorePh.Data.NikeStorePhContext _context;

        public IndexModel(NikeStorePh.Data.NikeStorePhContext context)
        {
            _context = context;
        }

        public IList<Product> Product { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Product = await _context.Product.ToListAsync();
        }
    }
}
