
using Entities.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAcces.Concrete
{
    public class TraversalDbContext: IdentityDbContext<AppUser, AppRole, int>
    {
        public DbSet<Destination> Destinations { get; set; }

        public DbSet<Guide> Guides { get; set; }

        public DbSet<Reservation> Reservations { get; set; }

        public DbSet<Comment> Comments { get; set; }

        public DbSet<Contact> Contacts { get; set; }

        public DbSet<Message> Messages { get; set; }

        public DbSet<About> Abouts { get; set; }

        public DbSet<Feature> Features { get; set; }

        public DbSet<Newsletter> Newsletters { get; set; }

        public DbSet<Blog> Blogs { get; set; }

        public DbSet<BlogComment> BlogComments { get; set; }
        public DbSet<Feature2> feature2s { get; set; }
        public DbSet<Testimonial> testimonials { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=(localdb)\\MSSQLLocalDB;database=CoreTraversalDb;integrated security=true;");
        }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Message>()
                .HasOne(x => x.SenderUser)
                .WithMany(y => y.SenderMessages)
                .HasForeignKey(z => z.SenderID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Message>()
           .HasOne(x => x.ReceiverUser)
           .WithMany(x => x.ReceiverMessages)
           .HasForeignKey(x => x.ReceiverID)
           .OnDelete(DeleteBehavior.Restrict);

        }   



    }
}
