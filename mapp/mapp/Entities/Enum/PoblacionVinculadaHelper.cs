namespace mapp.Entities.Enums;

public static class PoblacionVinculadaHelper
{
    public static string ToPoblacionString(this PoblacionVinculadaEnum poblacion)
    {
        return poblacion switch
        {
            PoblacionVinculadaEnum.Ninos => "ninos",
            PoblacionVinculadaEnum.Adolescentes => "adolescentes",
            PoblacionVinculadaEnum.Jovenes => "jovenes",
            PoblacionVinculadaEnum.Adultos => "adultos",
            PoblacionVinculadaEnum.Mayores => "mayores",
            PoblacionVinculadaEnum.Familias => "familias",
            PoblacionVinculadaEnum.Otros => "otros",
            _ => "otros"
        };
    }

    public static bool TryParsePoblacion(string poblacionString, out PoblacionVinculadaEnum poblacion)
    {
        poblacion = poblacionString.ToLowerInvariant() switch
        {
            "ninos" => PoblacionVinculadaEnum.Ninos,
            "adolescentes" => PoblacionVinculadaEnum.Adolescentes,
            "jovenes" => PoblacionVinculadaEnum.Jovenes,
            "adultos" => PoblacionVinculadaEnum.Adultos,
            "mayores" => PoblacionVinculadaEnum.Mayores,
            "familias" => PoblacionVinculadaEnum.Familias,
            "otros" => PoblacionVinculadaEnum.Otros,
            _ => PoblacionVinculadaEnum.Otros
        };
        return poblacionString.ToLowerInvariant() is "ninos" or "adolescentes" or "jovenes" or "adultos" or "mayores" or "familias" or "otros";
    }
}
