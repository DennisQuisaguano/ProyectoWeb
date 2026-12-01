namespace SistemaGastronomico.Application.Promociones;

using System;

public static class PromocionMensajeHelper
{
    public static string ConstruirMensaje(
        string nombreLocal,
        string titulo,
        decimal precio,
        DateTime fechaInicioUtc,
        DateTime fechaFinUtc,
        string? diasValidos,
        bool esActualizacion)
    {
        // Convertir a hora local de Ecuador (UTC-5)
        var ecuadorInicio = fechaInicioUtc.AddHours(-5);
        var ecuadorFin = fechaFinUtc.AddHours(-5);
        var hoyEcuador = DateTime.UtcNow.AddHours(-5).Date;

        var precioTexto = $"${precio:F2}";
        var prefijo = esActualizacion ? "¡Oferta actualizada en" : "¡Nueva oferta en";

        string textoFecha;
        if (ecuadorInicio.Date == ecuadorFin.Date)
        {
            textoFecha = $"válida el {ecuadorInicio:dd/MM}";
        }
        else if (ecuadorInicio.Date > hoyEcuador)
        {
            textoFecha = $"inicia el {ecuadorInicio:dd/MM} hasta el {ecuadorFin:dd/MM}";
        }
        else
        {
            textoFecha = $"válida hasta el {ecuadorFin:dd/MM}";
        }

        var textoDias = !string.IsNullOrWhiteSpace(diasValidos) ? $", Días ({diasValidos})" : "";

        return $"{prefijo} {nombreLocal}! {titulo} por solo {precioTexto}, {textoFecha}{textoDias}.";
    }
}
