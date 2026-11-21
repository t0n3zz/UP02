using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace ToyStore.Helpers
{
    /// <summary>
    /// Сохранение и удаление фотографий товаров в папке приложения.
    /// </summary>
    public static class ImageHelper
    {
        /// <summary>
        /// Максимальная ширина сохраняемого фото, пикселей.
        /// </summary>
        public const int MaxWidth = 300;
        /// <summary>
        /// Максимальная высота сохраняемого фото, пикселей.
        /// </summary>
        public const int MaxHeight = 200;
        private const string PhotoFolder = "Products";

        private static string PhotoDirectory
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PhotoFolder); }
        }

        /// <summary>
        /// Уменьшает изображение до размера не более 300×200 пикселей с сохранением пропорций и сохраняет его в папку Products.
        /// </summary>
        /// <param name="sourcePath">Полный путь к исходному изображению.</param>
        /// <param name="article">Артикул товара.</param>
        /// <returns>Путь к сохранённому файлу относительно папки приложения.</returns>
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

                // маленькие картинки не растягиваем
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

        /// <summary>
        /// Удаляет файл фото, если он существует; ошибки доступа к файлу игнорируются.
        /// </summary>
        /// <param name="relativePath">Путь к файлу относительно папки приложения.</param>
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
