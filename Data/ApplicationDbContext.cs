using ActivityManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ActivityManager.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Progress> Progresses => Set<Progress>();
    public DbSet<ItemType> ItemTypes => Set<ItemType>();
    public DbSet<Priority> Priorities => Set<Priority>();
    public DbSet<ImoArea> ImoAreas => Set<ImoArea>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<AssignedTo> AssignedTo => Set<AssignedTo>();
    public DbSet<KeyStakeholder> KeyStakeholders => Set<KeyStakeholder>();
    public DbSet<ActivityTask> ActivityTasks => Set<ActivityTask>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Activity>(entity =>
        {
            entity.ToTable("ACTIVITY");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Title).HasColumnName("TITLE");
            entity.Property(e => e.Description).HasColumnName("DESCRIPTION");
            entity.Property(e => e.CategoryId).HasColumnName("CATEGORYID");
            entity.Property(e => e.ProgressId).HasColumnName("PROGRESSID");
            entity.Property(e => e.PriorityId).HasColumnName("PRIORITYID");
            entity.Property(e => e.StartDate).HasColumnName("STARTDATE");
            entity.Property(e => e.DueDate).HasColumnName("DUEDATE");
            entity.Property(e => e.ImoContact).HasColumnName("IMOCONTACT");
            entity.Property(e => e.Notes).HasColumnName("NOTES");
            entity.Property(e => e.ImoArea).HasColumnName("IMOAREA");
            entity.Property(e => e.ItemType).HasColumnName("ITEMTYPE");
            entity.Property(e => e.Path).HasColumnName("PATH");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("CATEGORY");
            entity.HasKey(e => e.CategoryNumber);
            entity.Property(e => e.CategoryNumber).HasColumnName("CATEGORYNUMBER");
            entity.Property(e => e.Description).HasColumnName("DESCRIPTION");
            entity.Property(e => e.Active).HasColumnName("ACTIVE");
        });

        modelBuilder.Entity<Progress>(entity =>
        {
            entity.ToTable("PROGRESS");
            entity.HasKey(e => e.ProgressNumber);
            entity.Property(e => e.ProgressNumber).HasColumnName("PROGRESSNUMBER");
            entity.Property(e => e.Description).HasColumnName("DESCRIPTION");
            entity.Property(e => e.Active).HasColumnName("ACTIVE");
        });

        modelBuilder.Entity<ItemType>(entity =>
        {
            entity.ToTable("ITEMTYPE");
            entity.HasKey(e => e.ItemTypeNumber);
            entity.Property(e => e.ItemTypeNumber).HasColumnName("ITEMTYPENUMBER");
            entity.Property(e => e.Description).HasColumnName("DESCRIPTION");
            entity.Property(e => e.Active).HasColumnName("ACTIVE");
        });

        modelBuilder.Entity<Priority>(entity =>
        {
            entity.ToTable("PRIORITY");
            entity.HasKey(e => e.PriorityNumber);
            entity.Property(e => e.PriorityNumber).HasColumnName("PRIORITYNUMBER");
            entity.Property(e => e.Description).HasColumnName("DESCRIPTION");
            entity.Property(e => e.Active).HasColumnName("ACTIVE");
        });

        modelBuilder.Entity<ImoArea>(entity =>
        {
            entity.ToTable("IMOAREA");
            entity.HasKey(e => e.ImoAreaNumber);
            entity.Property(e => e.ImoAreaNumber).HasColumnName("IMOAREANUMBER");
            entity.Property(e => e.Description).HasColumnName("DESCRIPTION");
            entity.Property(e => e.Active).HasColumnName("ACTIVE");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("EMPLOYEE");
            entity.HasKey(e => e.EmployeeId);
            entity.Property(e => e.EmployeeId).HasColumnName("EMPLOYEEID");
            entity.Property(e => e.Name).HasColumnName("NAME");
            entity.Property(e => e.ManagerId).HasColumnName("MANAGERID");
        });

        modelBuilder.Entity<AssignedTo>(entity =>
        {
            entity.ToTable("ASSIGNEDTO");
            entity.HasKey(e => e.AssignedToNumber);
            entity.Property(e => e.AssignedToNumber).HasColumnName("ASSIGNEDTONUMBER");
            entity.Property(e => e.EmployeeId).HasColumnName("EMPLOYEEID");
            entity.Property(e => e.ActivityId).HasColumnName("ACTIVITYID");
        });

        modelBuilder.Entity<ActivityTask>(entity =>
        {
            entity.ToTable("ACTIVITYTASKS");
            entity.HasKey(e => e.TaskId);
            entity.Property(e => e.TaskId).HasColumnName("TASKID");
            entity.Property(e => e.Task).HasColumnName("TASK");
            entity.Property(e => e.ActivityId).HasColumnName("ACTIVITYID");
        });

        modelBuilder.Entity<KeyStakeholder>(entity =>
        {
            entity.ToTable("KEYSTAKEHOLDERS");
            entity.HasKey(e => e.KeyStakeholderId);
            entity.Property(e => e.KeyStakeholderId).HasColumnName("KEYSTAKEHOLDERID");
            entity.Property(e => e.EmployeeId).HasColumnName("EMPLOYEEID");
            entity.Property(e => e.ActivityId).HasColumnName("ACTIVITYID");
        });
    }
}
