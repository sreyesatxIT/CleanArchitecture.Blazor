// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Reflection;
using CleanArchitecture.Blazor.Domain.Common.Entities;
using CleanArchitecture.Blazor.Domain.Identity;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;

namespace CleanArchitecture.Blazor.Infrastructure.Persistence;

#nullable disable
public class ApplicationDbContext
    : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<Document> Documents { get; set; }
    public DbSet<Logger> Loggers { get; set; }
    public DbSet<PicklistSet> PicklistSets { get; set; }
    public DbSet<Contact> Contacts { get; set; }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // IGNORAR COMPLETAMENTE IDENTITY
        builder.Ignore<ApplicationUser>();
        builder.Ignore<ApplicationRole>();
        builder.Ignore<ApplicationUserLogin>();
        builder.Ignore<ApplicationUserRole>();
        builder.Ignore<ApplicationUserToken>();
        builder.Ignore<ApplicationUserClaim>();
        builder.Ignore<ApplicationRoleClaim>();

        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}