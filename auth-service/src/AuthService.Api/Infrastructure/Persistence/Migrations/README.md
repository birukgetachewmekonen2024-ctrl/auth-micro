# This file contains information about database migrations for the AuthService.Infrastructure project.

## Migrations Overview

This directory contains the Entity Framework Core migrations for the AuthService.Infrastructure project. Migrations are used to update the database schema in a controlled manner, allowing for versioning and rollback capabilities.

## Creating Migrations

To create a new migration, use the following command in the terminal:

```
dotnet ef migrations add <MigrationName>
```

Replace `<MigrationName>` with a descriptive name for the migration.

## Applying Migrations

To apply the migrations to the database, run the following command:

```
dotnet ef database update
```

This command will apply all pending migrations to the database.

## Migration Files

Each migration file contains the necessary code to update the database schema. The files are generated automatically and should not be edited manually. If changes are needed, create a new migration instead.

## Rollback Migrations

To rollback the last applied migration, use the following command:

```
dotnet ef database update <PreviousMigrationName>
```

Replace `<PreviousMigrationName>` with the name of the migration you want to rollback to.

## Best Practices

- Always create a backup of the database before applying migrations in production environments.
- Test migrations in a development environment before applying them to production.
- Keep migration files organized and remove any unnecessary migrations to maintain clarity.