namespace mapp.Entities.Enums
{
    public enum UserRoleEnum
    {
        Admin,
        Agente,
        Referente,
        Efector,
        Usmya,
        DefaultUser
    }

    /// <summary>
    /// Helper estático para validación y conversión de roles
    /// </summary>
    public static class UserRoleHelper
    {
        /// <summary>
        /// Convierte el enum a su representación en string (lowercase con underscore)
        /// </summary>
        public static string ToRoleString(this UserRoleEnum role)
        {
            return role switch
            {
                UserRoleEnum.Admin => "admin",
                UserRoleEnum.Agente => "agente",
                UserRoleEnum.Referente => "referente",
                UserRoleEnum.Efector => "efector",
                UserRoleEnum.Usmya => "usmya",
                UserRoleEnum.DefaultUser => "default_user",
                _ => "default_user"
            };
        }

        /// <summary>
        /// Convierte un string a enum UserRoleEnum (case-insensitive)
        /// </summary>
        public static bool TryParseRole(string roleString, out UserRoleEnum role)
        {
            role = UserRoleEnum.DefaultUser;
            
            if (string.IsNullOrWhiteSpace(roleString))
                return false;

            var normalized = roleString.ToLowerInvariant().Trim();
            
            role = normalized switch
            {
                "admin" => UserRoleEnum.Admin,
                "agente" => UserRoleEnum.Agente,
                "referente" => UserRoleEnum.Referente,
                "efector" => UserRoleEnum.Efector,
                "usmya" => UserRoleEnum.Usmya,
                "default_user" => UserRoleEnum.DefaultUser,
                _ => UserRoleEnum.DefaultUser
            };

            // Retorna true solo si el rol es válido
            return normalized is "admin" or "agente" or "referente" or "efector" or "usmya" or "default_user";
        }

        /// <summary>
        /// Obtiene todos los roles válidos como strings
        /// </summary>
        public static string[] GetValidRoles()
        {
            return new[] { "admin", "agente", "referente", "efector", "usmya", "default_user" };
        }

        /// <summary>
        /// Valida si un string corresponde a un rol válido
        /// </summary>
        public static bool IsValidRole(string roleString)
        {
            return TryParseRole(roleString, out _);
        }
    }
}

