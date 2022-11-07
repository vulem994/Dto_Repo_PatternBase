using Microsoft.EntityFrameworkCore;
using RepoModel.RepoModels.Implementations.User;
using System;
using System.Collections.Generic;
using System.Text;

namespace EntitiyFrameworkContextRepository.Context
{
    public class MainDbContext : DbContext
    {
        public MainDbContext()
        {

        }
        public MainDbContext(DbContextOptions<MainDbContext> options)
           : base(options)
        {

        }

        public DbSet<RepoUser> Users { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseLazyLoadingProxies();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region RepoUser
            modelBuilder.Entity<RepoUser>(entity =>
            {
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.PhoneNumber).IsUnique();
                entity.HasIndex(e => e.PhoneNumber1).IsUnique();
            });
            #endregion
       
            base.OnModelCreating(modelBuilder);
        }
    }//[Class]
}//[Namespace]
