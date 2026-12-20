using RepairIT.Shared.Users;

namespace RepairIT.UserService;

public static class UserSeed
{
    public static List<User> Users() =>
        [
            new()
            {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000001"),
                LastName = "Martin",
                FirstName = "Alice",
                Email = "alice.martin@repairit.fr",
                Role = Role.Admin,
            },
            new()
            {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000002"),
                LastName = "Bernard",
                FirstName = "Lucas",
                Email = "lucas.bernard@repairit.fr",
                Role = Role.Manager,
            },
            new()
            {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000003"),
                LastName = "Dubois",
                FirstName = "Emma",
                Email = "emma.dubois@repairit.fr",
                Role = Role.Manager,
            },
        ];
}
