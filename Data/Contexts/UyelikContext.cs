using Core.Concretes.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Data.Contexts
{
    // DbContext -> IdentityDbContext<TUser,TRole,TKey> -> UyelikContext
    public class UyelikContext : IdentityDbContext<Member, MemberRole, string>
    {
        public UyelikContext(DbContextOptions<UyelikContext> options) : base(options)
        {

        }
    }
}
