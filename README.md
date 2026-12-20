# RepairIT

**Binôme :** Mickael Céraline, Victor Guilleray

Application de vente et de réparation d'ordinateurs, découpée en microservices ASP.NET Core avec un front Blazor.

## Lancement

`start-all.cmd` démarre PostgreSQL avec Docker (conteneur `repairit-postgres`, port 5432, utilisateur `postgres` / mot de passe `postgres`), puis compile et lance tous les projets. Le port 5432 doit être libre.

## Modèles de BD

PostgreSQL, une base par service.

- **Computer** : Id, Brand, Model, Type, Processor, RamInGb, StorageInGb, Price, Stock
- **User** : Id, KeycloakUserId, LastName, FirstName, Email, Role
- **Customer** : Id, LastName, FirstName, PhoneNumber, PostalAddress
- **Repair** : Id, DropOffDate, ClosingDate, Status, Type, Amount, CustomerId, ComputerId, UserId

Le sujet demande d'enregistrer et de clôturer une réparation : une réparation est créée `Pending` et passe à `Completed` à la clôture. Les autres statuts du sujet (`Diagnostic`, `InProgress`, `Delivered`, `Cancelled`) sont déjà dans le modèle mais aucun endpoint ne les utilise pour l'instant.

- **Sale** : Id, SaleDate, Amount, CustomerId, UserId, ComputerId

Le chiffre d'affaires par mois, le top des ordinateurs vendus et les statistiques ne sont pas stockés : ils sont calculés à la demande avec des requêtes LINQ (`GroupBy`, `Sum`, `Count`) exécutées par PostgreSQL. L'endpoint `api/sales/dashboard` les regroupe pour le tableau de bord.

## Choix techniques

- **Pattern Result / Error** : les services ne lèvent pas d'exception pour les cas métier, ils renvoient un `Result` (succès ou `Error`). Les erreurs sont centralisées dans des classes `XxxErrors` (`ComputerErrors`, `RepairErrors`...), et les contrôleurs les traduisent en codes HTTP (404, 409).
- **Données de test** : les ordinateurs, utilisateurs et clients créés au démarrage ont des identifiants fixes, pour que les ventes de test pointent vers des enregistrements qui existent dans les autres services.
- **Tests** : xUnit avec Moq et Moq.EntityFrameworkCore pour simuler le `DbContext`, Shouldly pour des assertions lisibles et AutoFixture pour générer les données de test.
