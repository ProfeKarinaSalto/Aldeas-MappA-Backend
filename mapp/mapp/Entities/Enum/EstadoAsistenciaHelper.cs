namespace mapp.Entities.Enums;

public static class EstadoAsistenciaHelper
{
    public static string ToEstadoString(this EstadoAsistenciaEnum estado)
    {
        return estado switch
        {
            EstadoAsistenciaEnum.Presente => "presente",
            EstadoAsistenciaEnum.Ausente => "ausente",
            _ => "ausente"
        };
    }

    public static bool TryParseEstado(string estadoString, out EstadoAsistenciaEnum estado)
    {
        var lowerEstado = estadoString.ToLowerInvariant();
        switch (lowerEstado)
        {
            case "presente":
                estado = EstadoAsistenciaEnum.Presente;
                return true;
            case "ausente":
                estado = EstadoAsistenciaEnum.Ausente;
                return true;
            default:
                estado = default;
                return false;
        }
    }
}
