using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace ToyStore.Helpers
{
    /// <summary>
    /// Product photos. The task caps them at 300x200, keeps the file next to the
    /// executable and stores only the relative path in the database.
    /// </summary>
    public static class ImageHelper
    {
        public const int MaxWidth = 300;
        public const int MaxHeight = 200;
        private const string PhotoFolder = "Products";

        private static string PhotoDirectory
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PhotoFolder); }
        }

        /// <summary>
        /// Shrinks the picture to fit 300x200 without distorting it and saves it under a
        /// unique name. Returns the relative path to store in the database.
        /// </summary>
        public static string SaveResized(string sourcePath, string article)
        {
            if (!Directory.Exists(PhotoDirectory))
            {
                Directory.CreateDirectory(PhotoDirectory);
            }

            string fileName = BuildFileName(article);
            string targetPath = Path.Combine(PhotoDirectory, fileName);

            using (Image source = Image.FromFile(sourcePath))
            {
                double ratio = Math.Min((double)MaxWidth / source.Width,
                                        (double)MaxHeight / source.Height);

                // Не растягиваем изображения, которые и так меньше рамки.
                if (ratio > 1)
                {
                    ratio = 1;
                }

                int width = Math.Max(1, (int)Math.Round(source.Width * ratio));
                int height = Math.Max(1, (int)Math.Round(source.Height * ratio));

                using (Bitmap resized = new Bitmap(width, height))
                using (Graphics graphics = Graphics.FromImage(resized))
                {
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.SmoothingMode = SmoothingMode.HighQuality;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    graphics.DrawImage(source, 0, 0, width, height);
                    resized.Save(targetPath, ImageFormat.Jpeg);
                }
            }

            return Path.Combine(PhotoFolder, fileName);
        }

        /// <summary>Removes the previous file so replaced photos do not pile up on disk.</summary>
        public static void DeleteIfExists(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return;
            }

            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);

            try
            {
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }
            catch (IOException)
            {
                // Файл занят другим процессом — не повод валить сохранение товара.
            }
        }

        private static string BuildFileName(string article)
        {
            string safeArticle = string.IsNullOrWhiteSpace(article) ? "product" : article.Trim();

            foreach (char invalid in Path.GetInvalidFileNameChars())
            {
                safeArticle = safeArticle.Replace(invalid, '_');
            }

            return safeArticle + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".jpg";
        }
    }
}
