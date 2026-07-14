using LoadBear.Api.Models;
using LoadBear.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace LoadBear.Api.Data;

// Pre-seeded accounts per PRD Section 3.4/9.1 — there's no self-registration or
// user-management screen in MVP, so every login-capable account is seeded here.
// Password for all three is "ChangeMe123!"; the hash below is a fixed BCrypt digest
// of that value (not recomputed at runtime) so the seed data stays identical across
// every model build and doesn't produce spurious pending-migration diffs.
public static class SeedData
{
    private const string SeedPasswordHash = "$2a$11$dJtja3WNMMh7w5XIaEadYeGT5e/xByox0O5bEuOupZDymgLuFl/gS";
    private static readonly DateTime SeedCreatedAtUtc = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Email = "manager@loadbear.dev",
                DisplayName = "Jordan Manager",
                Role = UserRole.Manager,
                PasswordHash = SeedPasswordHash,
                CreatedAtUtc = SeedCreatedAtUtc
            },
            new User
            {
                Id = 2,
                Email = "teamlead@loadbear.dev",
                DisplayName = "Riley TeamLead",
                Role = UserRole.TeamLead,
                PasswordHash = SeedPasswordHash,
                CreatedAtUtc = SeedCreatedAtUtc
            },
            new User
            {
                Id = 3,
                Email = "hr@loadbear.dev",
                DisplayName = "Casey HR",
                Role = UserRole.HR,
                PasswordHash = SeedPasswordHash,
                CreatedAtUtc = SeedCreatedAtUtc
            }
        );
    }
}
