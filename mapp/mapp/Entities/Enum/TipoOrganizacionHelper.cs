namespace mapp.Entities.Enums;

public static class TipoOrganizacionHelper
{
    public static string ToTipoOrganizacionString(this TipoOrganizacionEnum tipo)
    {
        return tipo switch
        {
            TipoOrganizacionEnum.Estatal => "estatal",
            TipoOrganizacionEnum.Comunitario => "comunitario",
            TipoOrganizacionEnum.Educacion => "educacion",
            TipoOrganizacionEnum.Merendero => "merendero",
            TipoOrganizacionEnum.Comedor => "comedor",
            TipoOrganizacionEnum.Deportiva => "deportiva",
            TipoOrganizacionEnum.Religiosa => "religiosa",
            TipoOrganizacionEnum.CentroVecinal => "centro_vecinal",
            TipoOrganizacionEnum.Otros => "otros",
            _ => "otros"
        };
    }

    public static bool TryParseTipoOrganizacion(string tipoString, out TipoOrganizacionEnum tipo)
    {
        var lowerTipo = tipoString.ToLowerInvariant();
        switch (lowerTipo)
        {
            case "estatal":
                tipo = TipoOrganizacionEnum.Estatal;
                return true;
            case "comunitario":
                tipo = TipoOrganizacionEnum.Comunitario;
                return true;
            case "educacion":
                tipo = TipoOrganizacionEnum.Educacion;
                return true;
            case "merendero":
                tipo = TipoOrganizacionEnum.Merendero;
                return true;
            case "comedor":
                tipo = TipoOrganizacionEnum.Comedor;
                return true;
            case "deportiva":
                tipo = TipoOrganizacionEnum.Deportiva;
                return true;
            case "religiosa":
                tipo = TipoOrganizacionEnum.Religiosa;
                return true;
            case "centro_vecinal":
                tipo = TipoOrganizacionEnum.CentroVecinal;
                return true;
            case "otros":
                tipo = TipoOrganizacionEnum.Otros;
                return true;
            default:
                tipo = default;
                return false;
        }
    }
}
