using BasarSoft.Dtos;
using BasarSoft.Entity;
using NetTopologySuite.Geometries;

namespace BasarSoft.Validation
{
    public static class GeometryBusinessRules
    {
        private const double RadiusMeters = 500.0;

        public static (bool IsValid, string Message) Validate(GeometryDto dto, IEnumerable<GeometryItem> existing)
        {
            if (dto == null)
                return (false, "Geometry cannot be null.");

            if (existing == null || !existing.Any())
                return (true, "");

            // Yeni geometriyi oluştur
            var reader = new NetTopologySuite.IO.WKTReader();
            Geometry newGeo = reader.Read(dto.Wkt);

            foreach (var item in existing)
            {
                // DB'deki geometriyi al
                var existingGeo = item.Geo;

                // 500 m içinde mi kontrol et
                if (existingGeo.IsWithinDistance(newGeo, RadiusMeters))
                {
                    // Kind aynı değilse → hata
                    if (item.Kind != dto.Kind)
                    {
                        return (false, $"500 m içinde farklı Kind eklenemez. Mevcut: {item.Kind}, Yeni: {dto.Kind}");
                    }
                }
            }

            return (true, "");
        }
    }
}
