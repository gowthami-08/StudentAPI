//Defines which Entities EF core manages.

using Microsoft.EntityFrameworkCore; //imports EF core Classes and functionality
using MyFirstApi.Models; //imports student Model that we created in the model foler
namespace MyFirstApi.Data
{
    //AppDbContext - className
    //DbContext - The parent class provided by the EF Core
    //the AppDbContext inherits the properties of DbContext
    public class AppDbContext : DbContext
    {
        //DBContextOptions - contains DB Confguartions
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<CourseGrade> Coursegrades { get; set; }
        //added the Model(AppUser) to the DB 
        public DbSet<AppUser> Users { get; set; }

        //Ensures that no two accounts can have same email by creating the unique db index on the coulmn email 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AppUser>()
                .HasIndex(u => u.Email)
                .IsUnique();
        }
    }
}
   