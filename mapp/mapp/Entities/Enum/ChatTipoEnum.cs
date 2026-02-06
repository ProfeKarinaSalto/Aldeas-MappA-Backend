namespace mapp.Entities.Enums
{
    /// <summary>
    /// Tipos de chat disponibles en el sistema
    /// </summary>
    public enum ChatTipoEnum
    {
        General,
        Tratante
    }

    /// <summary>
    /// Helper estático para validación y conversión de tipos de chat
    /// </summary>
    public static class ChatTipoHelper
    {
        /// <summary>
        /// Convierte el enum a su representación en string (lowercase)
        /// </summary>
        public static string ToTipoString(this ChatTipoEnum tipo)
        {
            return tipo switch
            {
                ChatTipoEnum.General => "general",
                ChatTipoEnum.Tratante => "tratante",
                _ => "general"
            };
        }

        /// <summary>
        /// Convierte un string a enum ChatTipoEnum (case-insensitive)
        /// </summary>
        public static bool TryParseTipo(string tipoString, out ChatTipoEnum tipo)
        {
            tipo = ChatTipoEnum.General;
            
            if (string.IsNullOrWhiteSpace(tipoString))
                return false;

            var normalized = tipoString.ToLowerInvariant().Trim();
            
            tipo = normalized switch
            {
                "general" => ChatTipoEnum.General,
                "tratante" => ChatTipoEnum.Tratante,
                _ => ChatTipoEnum.General
            };
            
            return normalized is "general" or "tratante";
        }

        /// <summary>
        /// Obtiene todos los tipos válidos como strings
        /// </summary>
        public static IEnumerable<string> GetValidTipos()
        {
            return new[] { "general", "tratante" };
        }
    }
}
