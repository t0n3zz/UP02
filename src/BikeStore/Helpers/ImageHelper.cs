using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace BikeStore.Helpers
{
    /// <summary>
    /// Сохранение и удаление фотографий товаров в папке приложения.
    /// </summary>
    public static class ImageHelper
    {
        private const int MaxWidth = 300;
        private const int MaxHeight = 200;
        private const string PhotoFolder = "Products";

        /// <summary>
        /// Возвращает полный путь к файлу относительно папки приложения.
        /// </summary>
        /// <param name="relativePath">Путь к файлу относительно папки приложения.</param>
        /// <returns>Полный путь к файлу.</returns>
        private static string FullPath(string relativePath)
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
        }

        /// <summary>
        /// Уменьшает изображение до размера не более 300×200 пикселей с сохранением пропорций (маленькие не увеличивает) и сохраняет его в папку Products под уникальным именем.
        /// </summary>
        /// <param name="sourcePath">Полный путь к исходному изображению.</param>
        /// <param name="article">Артикул товара.</param>
        /// <returns>Путь к сохранённому файлу относительно папки приложения.</returns>
        public static string SaveResized(string sourcePath, string article)
        {
            string folder = FullPath(PhotoFolder);

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string relativePath = Path.Combine(PhotoFolder, BuildFileName(article));

            using (Image source = Image.FromFile(sourcePath))
            {
                double ratio = Math.Min((double)MaxWidth / source.Width,
                                        (double)MaxHeight / source.Height);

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
                    resized.Save(FullPath(relativePath), ImageFormat.Jpeg);
                }
            }

            return relativePath;
        }

        /// <summary>
        /// Удаляет файл фото, если он существует.
        /// </summary>
        /// <param name="relativePath">Путь к файлу относительно папки приложения.</param>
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

        /// <summary>
        /// Формирует уникальное имя файла фото из артикула и текущего времени.
        /// </summary>
        /// <param name="article">Артикул товара.</param>
        /// <returns>Имя файла.</returns>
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
