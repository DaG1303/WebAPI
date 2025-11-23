using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Core.Models;

namespace DataAccess
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) 
            : base(options) { }

        public DbSet<NoteEntity> Notes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<NoteEntity>().HasKey(e => e.Id);
            modelBuilder.Entity<NoteEntity>().Property(e => e.Text)
                .HasMaxLength(Note.MAX_TEXT_LENGHT);
            base.OnModelCreating(modelBuilder);
        }
    }
}
