using CustomerManagement.Data;
using CustomerManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerManagement.Services
{
    public static class ShopSeeder
    {
        public static async Task SeedAsync(CustomerDbContext db, string webRootPath)
        {
            var seedDir = Path.Combine(webRootPath, "uploads", "seed");
            Directory.CreateDirectory(seedDir);

            // Generate real valid PNG files on disk with rich artisan colors
            CreateSolidPng(Path.Combine(seedDir, "vase1.png"), 181, 101, 69);    // Terracotta
            CreateSolidPng(Path.Combine(seedDir, "vase2.png"), 212, 163, 115);   // Warm Sand
            CreateSolidPng(Path.Combine(seedDir, "lamp1.png"), 65, 53, 46);      // Dark Bronze
            CreateSolidPng(Path.Combine(seedDir, "basket1.png"), 196, 154, 108); // Seagrass
            CreateSolidPng(Path.Combine(seedDir, "wood1.png"), 127, 79, 36);     // Olive Wood
            CreateSolidPng(Path.Combine(seedDir, "macrame1.png"), 213, 189, 175);// Natural Cotton

            var existing = await db.Products.ToListAsync();
            if (existing.Any())
            {
                foreach (var p in existing)
                {
                    if (p.ThumbnailPath != null && p.ThumbnailPath.EndsWith(".svg"))
                        p.ThumbnailPath = p.ThumbnailPath.Replace(".svg", ".png");
                }
                var imgs = await db.ProductImages.ToListAsync();
                foreach (var i in imgs)
                {
                    if (i.ImagePath.EndsWith(".svg"))
                        i.ImagePath = i.ImagePath.Replace(".svg", ".png");
                }
                await db.SaveChangesAsync();
                return;
            }

            if (await db.Categories.AnyAsync()) return;

            var catCeramics = new Category { NameAr = "فخار وخزف يدوي", NameEn = "Handmade Ceramics", NameFr = "Céramique Artisanale" };
            var catLighting = new Category { NameAr = "إضاءة وفوانيس", NameEn = "Artisan Lighting", NameFr = "Luminaires Artisanaux" };
            var catWood = new Category { NameAr = "تحف خشبية منحوتة", NameEn = "Carved Woodwork", NameFr = "Bois Sculpté" };
            var catTextiles = new Category { NameAr = "منسوجات ومكرمية", NameEn = "Woven & Macramé", NameFr = "Tissage et Macramé" };

            db.Categories.AddRange(catCeramics, catLighting, catWood, catTextiles);
            await db.SaveChangesAsync();

            var products = new List<CustomerManagement.Models.Product>
            {
                new() { NameAr = "مزهرية طين تيراكوتا ريفية", NameEn = "Rustic Terracotta Clay Vase", NameFr = "Vase Rustique en Terre Cuite", DescriptionAr = "مزهرية فخارية مصنوعة يدوياً على دولاب الخزاف بلمسة ريفية دافئة تناسب الزهور المجففة.", DescriptionEn = "Hand-thrown terracotta clay vase with a warm matte finish, ideal for dried botanicals.", DescriptionFr = "Vase en argile terre cuite façonné à la main avec une finition mate chaleureuse.", Price = 45.00m, IsActive = true, CategoryId = catCeramics.Id, ThumbnailPath = "/uploads/seed/vase1.png", Images = new List<ProductImage> { new() { ImagePath = "/uploads/seed/vase2.png" } } },
                new() { NameAr = "طقم أباريق سيراميك مزجج", NameEn = "Glazed Ceramic Pitcher Set", NameFr = "Ensemble de Pichets en Céramique", DescriptionAr = "طقم سيراميك فاخر مطلي يدوياً بدرجات الأبيض والرملي لإضفاء أناقة على طاولتك.", DescriptionEn = "Hand-glazed ceramic vessels crafted in small batches with organic sandy tones.", DescriptionFr = "Récipients en céramique émaillée à la main aux tons sableux organiques.", Price = 68.00m, IsActive = true, CategoryId = catCeramics.Id, ThumbnailPath = "/uploads/seed/vase2.png", Images = new List<ProductImage> { new() { ImagePath = "/uploads/seed/vase1.png" } } },
                new() { NameAr = "مصباح معلق من النحاس المخرم", NameEn = "Pierced Brass Pendant Lamp", NameFr = "Suspension en Laiton Ciselé", DescriptionAr = "مصباح يدوي من النحاس الأصفر يعكس ظلالاً هندسية ساحرة في أرجاء الغرفة.", DescriptionEn = "Hand-hammered brass pendant lamp casting warm geometric light patterns.", DescriptionFr = "Lampe suspendue en laiton martelé à la main projetant des motifs géométriques.", Price = 120.00m, IsActive = true, CategoryId = catLighting.Id, ThumbnailPath = "/uploads/seed/lamp1.png" },
                new() { NameAr = "سلة خوص مجدولة يدوياً", NameEn = "Handwoven Seagrass Basket", NameFr = "Panier Tressé en Jonc de Mer", DescriptionAr = "سلة تخزين وديكور من الألياف الطبيعية المجدولة بعناية فائقة.", DescriptionEn = "Eco-friendly woven natural fiber basket perfect for living room storage or plants.", DescriptionFr = "Panier écologique en fibres naturelles tressées, parfait pour le salon.", Price = 38.00m, IsActive = true, CategoryId = catTextiles.Id, ThumbnailPath = "/uploads/seed/basket1.png" },
                new() { NameAr = "صينية تقديم خشب زيتون محفور", NameEn = "Carved Olive Wood Tray", NameFr = "Plateau Sculpté en Bois d'Olivier", DescriptionAr = "صينية منحوتة من قطعة واحدة من خشب الزيتون الطبيعي بعروق فريدة.", DescriptionEn = "Hand-carved from a single piece of natural olive wood showcasing rich grain patterns.", DescriptionFr = "Sculpté à la main dans une seule pièce de bois d'olivier naturel.", Price = 55.00m, IsActive = true, CategoryId = catWood.Id, ThumbnailPath = "/uploads/seed/wood1.png" },
                new() { NameAr = "معلقة حائط مكرمية قطن طبيعي", NameEn = "Natural Cotton Wall Macramé", NameFr = "Tentüre Murale en Macramé", DescriptionAr = "لوحة جدارية من خيوط القطن العضوي المجدولة يدوياً بتصميم بوهيمي أنيق.", DescriptionEn = "Intricately knotted organic cotton wall hanging adding texture and warmth.", DescriptionFr = "Suspension murale en coton biologique nouée à la main.", Price = 49.00m, IsActive = true, CategoryId = catTextiles.Id, ThumbnailPath = "/uploads/seed/macrame1.png" }
            };

            db.Products.AddRange(products);
            await db.SaveChangesAsync();
        }

        private static void CreateSolidPng(string filePath, byte r, byte g, byte b)
        {
            // Minimal valid 1x1 PNG with custom RGB color
            byte[] pngHeader = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
            byte[] ihdr = { 0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52, 0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01, 0x08, 0x02, 0x00, 0x00, 0x00, 0x90, 0x77, 0x53, 0xDE };
            byte[] raw = { 0x00, r, g, b };
            using var ms = new MemoryStream();
            using (var ds = new System.IO.Compression.DeflateStream(ms, System.IO.Compression.CompressionLevel.Fastest, true))
                ds.Write(raw, 0, raw.Length);
            var compressed = ms.ToArray();
            var zlib = new byte[compressed.Length + 6];
            zlib[0] = 0x78; zlib[1] = 0x01;
            Array.Copy(compressed, 0, zlib, 2, compressed.Length);
            uint adler = Adler32(raw);
            zlib[^4] = (byte)(adler >> 24); zlib[^3] = (byte)(adler >> 16); zlib[^2] = (byte)(adler >> 8); zlib[^1] = (byte)adler;

            using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            fs.Write(pngHeader);
            fs.Write(ihdr);
            WriteChunk(fs, "IDAT", zlib);
            WriteChunk(fs, "IEND", Array.Empty<byte>());
        }

        private static void WriteChunk(Stream s, string type, byte[] data)
        {
            var len = BitConverter.GetBytes(System.Net.IPAddress.HostToNetworkOrder(data.Length));
            var typeBytes = System.Text.Encoding.ASCII.GetBytes(type);
            s.Write(len);
            s.Write(typeBytes);
            s.Write(data);
            var crcData = new byte[typeBytes.Length + data.Length];
            Array.Copy(typeBytes, 0, crcData, 0, 4);
            Array.Copy(data, 0, crcData, 4, data.Length);
            var crc = BitConverter.GetBytes(System.Net.IPAddress.HostToNetworkOrder((int)Crc32(crcData)));
            s.Write(crc);
        }

        private static uint Adler32(byte[] data)
        {
            uint a = 1, b = 0;
            foreach (var d in data) { a = (a + d) % 65521; b = (b + a) % 65521; }
            return (b << 16) | a;
        }

        private static uint Crc32(byte[] data)
        {
            uint crc = 0xFFFFFFFF;
            foreach (var b in data)
            {
                crc ^= b;
                for (int i = 0; i < 8; i++) crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320 : crc >> 1;
            }
            return ~crc;
        }
    }
}
