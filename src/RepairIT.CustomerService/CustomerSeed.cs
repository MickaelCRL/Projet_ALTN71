using RepairIT.Shared.Customers;

namespace RepairIT.CustomerService;

public static class CustomerSeed
{
    public static List<Customer> Customers() =>
        [
            new()
            {
                LastName = "Petit",
                FirstName = "Hugo",
                PhoneNumber = "0612345678",
                PostalAddress = "12 rue de la Paix, 75002 Paris",
            },
            new()
            {
                LastName = "Moreau",
                FirstName = "Chloé",
                PhoneNumber = "0698765432",
                PostalAddress = "5 avenue Victor Hugo, 69003 Lyon",
            },
            new()
            {
                LastName = "Laurent",
                FirstName = "Nathan",
                PhoneNumber = "0755443322",
                PostalAddress = "8 boulevard Gambetta, 33000 Bordeaux",
            },
        ];
}
