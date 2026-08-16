using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Pluralize.NET;
using RequestApproval.Application.Common.Constants;
using RequestApproval.Application.Contracts;
using RequestApproval.Application.Contracts.Auth;
using RequestApproval.Domain.Base;
using RequestApproval.Infrastructure.Identity;
using System.Linq.Expressions;
using System.Reflection;

namespace RequestApproval.Infrastructure.Persistence;

internal sealed class AppDbContext(
    DbContextOptions<AppDbContext> options,
    ICurrentUserService currentUserService)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options),
      IAppDbContext
{
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetBaseValues();
        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        RegisterAllEntities<BaseEntity<int>>(modelBuilder, typeof(BaseEntity<>).Assembly);
        RegisterAllEntities<BaseEntity<long>>(modelBuilder, typeof(BaseEntity<>).Assembly);
        RegisterAllEntities<BaseEntity<string>>(modelBuilder, typeof(BaseEntity<>).Assembly);

        RegisterBaseEntityConfigurations(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        RegisterGlobalQueryFilters(modelBuilder);
    }

    public override int SaveChanges()
    {
        SetBaseValues();
        return base.SaveChanges();
    }

    private static void RegisterAllEntities<TBaseType>(ModelBuilder modelBuilder, params Assembly[] assemblies)
    {
        var types = assemblies.SelectMany(a => a.GetExportedTypes())
            .Where(c => c is { IsClass: true, IsAbstract: false, IsPublic: true } &&
                        typeof(TBaseType).IsAssignableFrom(c));
        Pluralizer pluralize = new();
        foreach (var type in types) modelBuilder.Entity(type).ToTable(pluralize.Pluralize(type.Name));
    }

    private static void RegisterBaseEntityConfigurations(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes().Select(e => e.ClrType))
        {
            if (typeof(BaseEntity<long>).IsAssignableFrom(entityType))
            {
                modelBuilder.Entity(entityType)
                    .HasKey(nameof(BaseEntity<long>.Id));

                modelBuilder.Entity(entityType)
                    .Property<long>(nameof(BaseEntity<long>.Id))
                    .ValueGeneratedOnAdd();
            }

            if (typeof(BaseEntity<int>).IsAssignableFrom(entityType))
            {
                modelBuilder.Entity(entityType)
                    .HasKey(nameof(BaseEntity<int>.Id));

                modelBuilder.Entity(entityType)
                    .Property<int>(nameof(BaseEntity<int>.Id))
                    .ValueGeneratedOnAdd();
            }

            if (typeof(BaseEntity<string>).IsAssignableFrom(entityType))
            {
                modelBuilder.Entity(entityType)
                    .HasKey(nameof(BaseEntity<string>.Id));

                modelBuilder.Entity(entityType)
                    .Property<string>(nameof(BaseEntity<string>.Id))
                    .ValueGeneratedOnAdd();
            }

            if (typeof(IRemovable).IsAssignableFrom(entityType))
                modelBuilder.Entity(entityType)
                    .Property<string>(nameof(IRemovable.RemovedBy))
                    .HasColumnType(SqlColumnTypes.VarChar)
                    .HasMaxLength(100);

            if (typeof(IEditable).IsAssignableFrom(entityType))
                modelBuilder.Entity(entityType)
                    .Property<string>(nameof(IEditable.ModifiedBy))
                    .HasColumnType(SqlColumnTypes.VarChar)
                    .HasMaxLength(100);

            if (typeof(ICreatable).IsAssignableFrom(entityType))
                modelBuilder.Entity(entityType)
                    .Property<string>(nameof(ICreatable.CreatedBy))
                    .HasColumnType(SqlColumnTypes.VarChar)
                    .HasMaxLength(100);
        }
    }

    private void SetBaseValues()
    {
        foreach (var entry in ChangeTracker.Entries<ICreatable>()
                     .Where(entry => entry.State == EntityState.Added)
                     .Select(entry => entry.Entity))
        {
            entry.CreatedBy = currentUserService.UserId ?? "Seed";
            entry.CreatedOn = DateTime.UtcNow;
        }

        foreach (var entry in ChangeTracker.Entries<IEditable>()
                     .Where(entry => entry.State == EntityState.Modified)
                     .Select(entry => entry.Entity))
        {
            entry.ModifiedBy = currentUserService.UserId ?? "seed";
            entry.LastModifiedOn = DateTime.UtcNow;
        }

        foreach (var entry in ChangeTracker.Entries<IRemovable>())
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.IsRemoved = false;
                    break;

                case EntityState.Deleted:
                    entry.Entity.RemovedBy = currentUserService.UserId ?? "seed";
                    entry.Entity.RemovedOn = DateTime.UtcNow;
                    entry.Entity.IsRemoved = true;
                    entry.State = EntityState.Modified;
                    break;
            }
    }


    private static void RegisterGlobalQueryFilters(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
                     .Where(t => typeof(IRemovable).IsAssignableFrom(t.ClrType)))
        {
            // modify expression to handle soft delete query filter
            var parameter = Expression.Parameter(entityType.ClrType);
            Expression<Func<IRemovable, bool>> filterExpr = entity => !entity.IsRemoved;
            var body = ReplacingExpressionVisitor.Replace(filterExpr.Parameters[0], parameter,
                filterExpr.Body);
            var lambdaExpression = Expression.Lambda(body, parameter);

            entityType.SetQueryFilter(lambdaExpression);
        }
    }
}