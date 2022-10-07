using System;

namespace API_BE_HF.Utilidades
{

    public class Posicion
    {
        public Posicion(float latitud, float longitud)
        {
            Latitud = latitud;
            Longitud = longitud;
        }
        public float Latitud { get; set; }
        public float Longitud { get; set; }
    }

    public class CalcularPosicion
    {
        public float LatitudInicio { get; set; }
        public float LongitudInicio { get; set; }

        public float LatitudFin { get; set; }
        public float LongitudFin { get; set; }
    }

    public static class DistanciaGeoReferencia
    {
        public const float RadioTierraKm = 6378.0F;
        public static double DistanciaKm(Posicion posOrigen, Posicion posDestino)
        {
            var ld_distancia = RadioTierraKm * Math.Acos(Math.Cos(EnRadianes(90 - posOrigen.Latitud)) * Math.Cos(EnRadianes(90 - posDestino.Latitud)) + Math.Sin(EnRadianes(90 - posOrigen.Latitud)) *
                           Math.Sin(EnRadianes(90 - posDestino.Latitud)) * Math.Cos(EnRadianes(posOrigen.Longitud - posDestino.Longitud)));
            return ld_distancia;

        }
        static float EnRadianes(float valor)
        {
            return ((float)(Math.PI / 180)) * valor;
        }
    }


}
