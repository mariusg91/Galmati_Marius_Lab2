using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Galmati_Marius_Lab2.Models;

namespace Galmati_Marius_Lab2.Data
{
    public class Galmati_Marius_Lab2Context : DbContext
    {
        public Galmati_Marius_Lab2Context (DbContextOptions<Galmati_Marius_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Galmati_Marius_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Galmati_Marius_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Galmati_Marius_Lab2.Models.Authors> Authors { get; set; } = default!;
        public DbSet<Galmati_Marius_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Galmati_Marius_Lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Galmati_Marius_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
