using Microsoft.EntityFrameworkCore;
using SaveAndWatch.Entity.POCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaveAndWatch.DataAccess.DbContext
{
    public class SaveAndWatchLOGDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public SaveAndWatchLOGDbContext()
        {
            
        }
        public SaveAndWatchLOGDbContext(DbContextOptions dbContextOptions):base(dbContextOptions)
        {
            
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.\SQLEXPRESS;Database=SaveAndWatchLOGDb;TrustServerCertificate=True;Trusted_Connection=True;");
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LogType>().HasData(
                new LogType 
                { 
                    Id = 1, 
                    Active = true, 
                    CreatedTime = DateTime.Now, 
                    UpdatedTime = DateTime.Now, 
                    LogTypeName = "Insert" 
                },
                new LogType
                {
                    Id = 2,
                    Active = true,
                    CreatedTime = DateTime.Now,
                    UpdatedTime = DateTime.Now,
                    LogTypeName = "Update"
                },
                new LogType
                {
                    Id = 3,
                    Active = true,
                    CreatedTime = DateTime.Now,
                    UpdatedTime = DateTime.Now,
                    LogTypeName = "Delete"
                },
                new LogType
                {
                    Id = 4,
                    Active = true,
                    CreatedTime = DateTime.Now,
                    UpdatedTime = DateTime.Now,
                    LogTypeName = "Error"
                },
                new LogType
                {
                    Id = 5,
                    Active = true,
                    CreatedTime = DateTime.Now,
                    UpdatedTime = DateTime.Now,
                    LogTypeName = "Warning"
                },
                new LogType
                {
                    Id = 6,
                    Active = true,
                    CreatedTime = DateTime.Now,
                    UpdatedTime = DateTime.Now,
                    LogTypeName = "Non Validation"
                },
                new LogType
                {
                    Id = 7,
                    Active = true,
                    CreatedTime = DateTime.Now,
                    UpdatedTime = DateTime.Now,
                    LogTypeName = "Not Found"
                }
                );
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Log> Logs { get; set; }
        public DbSet<LogType> LogTypes { get; set; }
    }
}
