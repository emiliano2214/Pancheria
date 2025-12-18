// Utils/RolesCatalog.cs
namespace Pancheria.Utils
{
    public static class RolesCatalog
    {
        public const string Admin = "Admin";
        public const string Usuario = "Usuario";

        public static readonly IReadOnlyDictionary<string, string> DescriptionByName =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [Admin] = "Posee permiso total y asigna nuevos usuarios con rol",
                [Usuario] = "Es un visitante, puede navegar, pero no hace ABM"
            };

        public static bool IsAllowed(string roleName) => DescriptionByName.ContainsKey(roleName);

        public static string GetDescription(string roleName) =>
            DescriptionByName.TryGetValue(roleName, out var d)
                ? d
                : throw new InvalidOperationException($"Rol no permitido: {roleName}");
    }
}
