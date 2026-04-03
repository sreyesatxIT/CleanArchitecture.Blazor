using AdministracionIT.Server.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AdministracionIT.Server;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions options) : base(options)
    {
    }

    //protected override void OnModelCreating(ModelBuilder builder)
    //{
    //    base.OnModelCreating(builder);

    //    builder.HasDefaultSchema("Identity");
    //    builder.Entity<ApplicationUser>(entity =>
    //    {
    //        entity.ToTable(name: "User");
    //    }
    //    );

    //    builder.Entity<IdentityRole>(entity =>
    //    {
    //        entity.ToTable(name: "Role");
    //    }
    //    );


    //    builder.Entity<IdentityUserRole<string>>(entity =>
    //    {
    //        entity.ToTable(name: "UserRoles");
    //    }
    //    );


    //    builder.Entity<IdentityUserClaim<string>>(entity =>
    //    {
    //        entity.ToTable(name: "UserClaims");
    //    }
    //    );

    //    builder.Entity<IdentityUserLogin<string>>(entity =>
    //    {
    //        entity.ToTable(name: "UserLogin");
    //    }
    //    );

    //    builder.Entity<IdentityRoleClaim<string>>(entity =>
    //    {
    //        entity.ToTable(name: "RolClaims");
    //    }
    //    );


    //    builder.Entity<IdentityUserToken<string>>(entity =>
    //    {
    //        entity.ToTable(name: "UserTokens");
    //    }
    //    );
    //}
}
