using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskEFcore.Models;

namespace TaskEFcore.AppDbContext
{
    internal class MyDbcontext: DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<stdTakeCourse> stdTakeCourses { get; set; }
        public DbSet<crTeachIns> crTeachIns { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = .;Database = TaskEFcore ; Trusted_Connection = true ; TrustServerCertificate = true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //classify
            modelBuilder.Entity<Course>()
                        .HasOne<Topic>()
                        .WithMany();

            //location
            modelBuilder.Entity<Student>()
                        .HasOne<Department>()
                        .WithMany()
                        .HasForeignKey(d=>d.Id);
            //Manage
            modelBuilder.Entity<Instructor>()
                        .HasOne<Department>()
                        .WithOne()
                        ;

            //Contain
            modelBuilder.Entity<Department>()
                        .HasMany<Instructor>()
                        .WithOne()
                        .HasForeignKey(i => i.Id);




        }
    }
}
