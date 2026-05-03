
using InterviewLogicalQuestion.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace InterviewLogicalQuestion.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Employee> Employees { get; set; }
    }
}
