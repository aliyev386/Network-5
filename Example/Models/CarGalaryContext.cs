using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Models
{
    public class CarGalaryContext : DbContext
    {
        public CarGalaryContext() { }
        public CarGalaryContext(DbContextOptions<CarGalaryContext> options)
                    : base(options)
        {
        }
        public virtual DbSet<Car> Cars { get; set; }

        



    }
}
//scoffold