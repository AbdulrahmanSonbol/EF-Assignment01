using Assignment.ModleITI;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.DatabaseContext
{
    internal class ITIDbcontext : DbContext
    {

        #region OnConfiguring

        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.; Database=ITI; Trusted_Connection=true; TrustServerCertificate=true");
        }

        #endregion

        #region OnModelCreating

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course_Instrctor>()
                .HasKey(ci => new { ci.Ins_id, ci.Course_id });

            modelBuilder.Entity<Student_course>()
                .HasKey(sc => new { sc.Stud_Id, sc.Course_Id });

        }

        #endregion

        #region DbSet

        public DbSet<Student> Students { get; set; }

        public DbSet<Department> Departments { get; set; }

        public DbSet<Instructor> Instructors { get; set; }

        public DbSet<Course> Courses { get; set; }

        public DbSet<Topic> Topics { get; set; }

        public DbSet<Student_course> Student_Courses { get; set; }

        public DbSet<Course_Instrctor> Course_Instrctors { get; set; }

        #endregion

    }
}
