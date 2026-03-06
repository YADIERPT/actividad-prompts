# Resolución Ejercicio 3: Consulta de Historial de Ventas por Rango de Fechas

## Objetivo
Implementar una búsqueda de ventas filtrada por fechas y actualizar la interfaz de usuario de consola para consumirla.

## Pasos a Realizar:
1.  **SaleFilter**: Definido como un `record` para transportar los parámetros de búsqueda.
2.  **Interfaz IFetchSalesByFilterUseCase**: Creada en `Core/UseCases/IFetchSalesByFilterUseCase.cs`.
3.  **Implementación FetchSalesByFilterUseCase**: Creada en `Core/UseCases/FetchSalesByFilterUseCase.cs`.
    *   Consume el `ISaleRepository`.
4.  **Actualización de UI (Program.cs)**:
    *   Añadir nueva opción "6. Consultar ventas por fecha" (o integrada en una nueva opción).
    *   una Validación de fechas con `DateTime.TryParse`.
    *   un Formateo de tabla de resultados.
5.  **Inyección de Dependencias**: Registro del nuevo caso de uso.
