using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace BikeStore.Helpers
{
    public static class ImageHelper
    {
        private const int MaxWidth = 300;
        private const int MaxHeight = 200;
        private const string PhotoFolder = "Products";

        private static string FullPath(string relativePath)
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
        }

        public static string SaveResized(string sourcePath, string article)
        {
            string folder = FullPath(PhotoFolder);

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string relativePath = Path.Combine(PhotoFolder, article + ".jpg");

            using (Image source = Image.FromFile(sourcePath))
            {
                // Берём меньший коэффициент, чтобы вписаться в рамку без искажения пропорций.
                double ratio = Math.Min((double)MaxWidth / source.Width,
                                        (double)MaxHeight / source.Height);
                int width = Math.Max(1, (int)(source.Width * ratio));
                int height = Math.Max(1, (int)(source.Height * ratio));

                using (Bitmap resized = new Bitmap(source, width, height))
                {
                    resized.Save(FullPath(relativePath), ImageFormat.Jpeg);
                }
            }

            return relativePath;
        }

        public static void Delete(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return;
            }

            string path = FullPath(relativePath);

            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
