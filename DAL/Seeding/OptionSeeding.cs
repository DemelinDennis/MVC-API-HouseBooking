using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Seeding
{
    internal class OptionSeeding
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Option>().HasData(new Option { Id = 1, Name = "Huisdier meebrengen", Price = 20 });
            modelBuilder.Entity<Option>().HasData(new Option { Id = 2, Name = "parkeerplaats huren", Price = 10 });
            modelBuilder.Entity<Option>().HasData(new Option { Id = 3, Name = "fietsen huren", Price = 25 });
            modelBuilder.Entity<Option>().HasData(new Option { Id = 4, Name = "Liefdes packet", Price = 150 });
        }
    }
}
