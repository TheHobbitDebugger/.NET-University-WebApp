using DotNet1.Model;
using Microsoft.EntityFrameworkCore;

namespace DotNet1.Data
{
    public class DotNet1DBContext :DbContext
    {
        public DbSet<Dipartimento> Dipartimenti { get; set; }
       
        public DotNet1DBContext(DbContextOptions<DotNet1DBContext> options) : base(options)
        {
        }
    }

}
