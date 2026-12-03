namespace ProductManagement.Tests.Helpers;

internal static class TestData
{
    public const string AdminEmail = "admin@demo.com";
    public const string AdminPassword = "Admin12345";
    public const string LimitEmail = "limite@demo.com";
    public const string Monitor = "Monitor Samsung";

    public static string LimitPassword { get; } = string.Concat(Enumerable.Repeat("Demo1234", 8));

    public static ProductInput OriginalMonitor { get; } =
        new(Monitor, "Monitor de 24 pulgadas.", 12500m, 10);

    private static readonly Dictionary<string, Scenario> Scenarios = new()
    {
        ["CP01"] = new("CP-01", "HU-01 Iniciar sesión", "Camino feliz", "Credenciales válidas",
            "Acceso al listado.", "El listado y el cierre de sesión están visibles.", "CP-01_Login_ValidCredentials.png"),
        ["CP02"] = new("CP-02", "HU-01 Iniciar sesión", "Negativa", "Contraseña incorrecta",
            "Acceso rechazado.", "El formulario mostró el error de credenciales y el listado siguió protegido.",
            "CP-02_Login_InvalidCredentials.png"),
        ["CP03"] = new("CP-03", "HU-01 Iniciar sesión", "Límites", "Contraseña válida de 64 caracteres",
            "Acceso permitido.", "Chrome envió 64 caracteres y el listado quedó visible.",
            "CP-03_Login_MaximumPasswordLength.png"),
        ["CP04"] = new("CP-04", "HU-02 Registrar producto", "Camino feliz", "Registrar producto válido",
            "Producto visible en el listado.", "Se mostró la confirmación y todos los datos se conservaron al volver al listado.",
            "CP-04_Create_ValidProduct.png"),
        ["CP05"] = new("CP-05", "HU-02 Registrar producto", "Negativa", "Registrar producto con precio negativo",
            "Registro rechazado.", "El formulario mostró el error de precio y el listado no contiene el producto.",
            "CP-05_Create_NegativePrice.png"),
        ["CP06"] = new("CP-06", "HU-02 Registrar producto", "Límites", "Registrar nombre de 100 caracteres",
            "Registro permitido.", "El nombre de 100 caracteres se guardó íntegro.", "CP-06_Create_MaximumNameLength.png"),
        ["CP07"] = new("CP-07", "HU-03 Consultar productos", "Camino feliz", "Buscar producto existente",
            "Mostrar coincidencias.", "La búsqueda parcial en mayúsculas devolvió ambos productos Logitech.",
            "CP-07_Read_ExistingProduct.png"),
        ["CP08"] = new("CP-08", "HU-03 Consultar productos", "Negativa", "Buscar producto inexistente",
            "Mostrar mensaje sin resultados.", "El listado mostró el mensaje de búsqueda sin coincidencias.",
            "CP-08_Read_UnknownProduct.png"),
        ["CP09"] = new("CP-09", "HU-03 Consultar productos", "Límites", "Consultar listado con cero productos",
            "Mostrar estado vacío.", "El listado sin filtro mostró que aún no hay productos.", "CP-09_Read_EmptyList.png"),
        ["CP10"] = new("CP-10", "HU-04 Actualizar producto", "Camino feliz", "Actualizar producto válido",
            "Cambios almacenados.", "Se mostró la confirmación y se conservaron los cuatro cambios.",
            "CP-10_Update_ValidProduct.png"),
        ["CP11"] = new("CP-11", "HU-04 Actualizar producto", "Negativa", "Actualizar con nombre vacío",
            "Actualización rechazada.", "El nombre obligatorio generó un error y se conservaron los valores originales.",
            "CP-11_Update_EmptyName.png"),
        ["CP12"] = new("CP-12", "HU-04 Actualizar producto", "Límites", "Actualizar nombre con 101 caracteres",
            "Actualización rechazada.", "Se enviaron 101 caracteres, apareció el error de longitud y se conservaron los valores originales.",
            "CP-12_Update_ExceededNameLength.png"),
        ["CP13"] = new("CP-13", "HU-05 Eliminar producto", "Camino feliz", "Confirmar eliminación",
            "Producto eliminado.", "El producto seleccionado desapareció y los otros cuatro permanecieron.",
            "CP-13_Delete_Confirmed.png"),
        ["CP14"] = new("CP-14", "HU-05 Eliminar producto", "Negativa", "Cancelar eliminación",
            "Producto conservado.", "Los cinco productos y los datos del seleccionado se conservaron.",
            "CP-14_Delete_Cancelled.png"),
        ["CP15"] = new("CP-15", "HU-05 Eliminar producto", "Límites", "Eliminar el último producto",
            "Listado vacío.", "Se confirmó la eliminación y se mostró el estado vacío.", "CP-15_Delete_LastProduct.png")
    };

    public static Scenario GetScenario(string methodName) => Scenarios[methodName[..4]];
}
