# Mormor Dagnys Bageri – Avalonia

Avalonia-app mot PostgreSQL för leverantörer och råvaror.
Uppdelad i **Core**, **Infrastructure** och **Client**, med Generic Repository och DTOs.

## Kom igång
```bash
dotnet user-secrets set "ConnectionStrings:pgsql" "<din connection string>" --project Client
cd Client
dotnet run
```
Eller sätt **Client** som startprojekt och tryck **F5**. Migrationerna körs automatiskt vid start.

## ERD
```mermaid
erDiagram
    Supplier {
        int Id PK
        string Name
    }
    RawMaterial {
        int Id PK
        string Name
        decimal PricePerKg
        int SupplierId FK
    }
    Supplier |o--o{ RawMaterial : levererar
    Supplier }o--o{ Address : har
    City ||--o{ PostalCode : har
    PostalCode ||--o{ Address : har
    Product ||--o| Recipe : har
    Recipe ||--o{ RecipeRawMaterial : innehaller
    RawMaterial ||--o{ RecipeRawMaterial : ingar_i
    RawMaterial ||--o{ Purchase : kops_in
```
