using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TasksApi.Models;

namespace TasksApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TaskItem> Tasks => Set<TaskItem>();
}
