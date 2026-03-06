# Resolución Ejercicio 1: Gestión de Clientes

## Objetivo
Implementar la entidad Customer, su repositorio y la persistencia compatible con Native AOT.

## Pasos a Realizar:
1.  **Entidad Customer**: Crear en `Core/Entities/Customer.cs`.
    *   Uso de Primary Constructor.
    *   Validación de Email usando `field` de C# 14.
2.  **Interfaz ICustomerRepository**: Creada en `Core/Repositories/ICustomerRepository.cs`.
3.  **Implementación CustomerRepository**: Creada en `Infrastructure/Repositories/CustomerRepository.cs`.
    *   Uso de `SqlDataReader` para mapeo manual (Native AOT friendly).
    *   Implementación de `GetByEmailAsync` y `AddAsync`.
4.  **Inyección de Dependencias**: Registro del repositorio en `Program.cs`.
