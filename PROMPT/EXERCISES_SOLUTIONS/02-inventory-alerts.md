# Resolución Ejercicio 2: Sistema de Alertas de Inventario Crítico

## Objetivo
Implementar un caso de uso que permita identificar productos con bajo stock utilizando flujos de datos asíncronos (`IAsyncEnumerable`).

## Pasos a Realizar:
1.  **Interfaz ILowStockAlertUseCase**: Crear en `Core/UseCases/ILowStockAlertUseCase.cs`.
    *   Método `GetLowStockProductsAsync(int threshold)`.
2.  **Implementación LowStockAlertUseCaseImpl**: Creada en `Core/UseCases/LowStockAlertUseCaseImpl.cs`.
    *   Filtra productos desde el `IProductRepository`.
    *   Implementado con `yield return` para eficiencia de memoria.
3.  **Inyección de Dependencias**: Registro del caso de uso en `Program.cs`.
