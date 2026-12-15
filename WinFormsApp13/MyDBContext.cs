using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;



namespace WinFormsApp13
{
    public class MyDBContext : DbContext
    {
        public DbSet<AracStok> AracStoklar { get; set; }
        public DbSet<Musteri> Musteriler { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=VwBayiTakip;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}