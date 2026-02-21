using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Persistence;

public class EcommerceDbContext: IdentityDbContext<Usuario>
{
    public EcommerceDbContext(DbContextOptions<EcommerceDbContext> options) : base(options)
    { }
}
