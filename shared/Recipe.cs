using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SCS_Shared
{
    public class Recipe
    {
        public Guid Id { get; set; }

        public String Title { get; set; }

        public String CookingTime { get; set; }

        public bool IsHearted { get; set; }

        [JsonIgnore]
        public Image RecipeImage { get; set; }

        public string ImageBase64 { get; set; }

        [JsonConstructor]
        public Recipe() 
        {
        }

        public Recipe(String title, String cooking_time, bool is_hearted, Image image)
        {
            this.Id = Guid.NewGuid();
            this.Title = title;
            this.CookingTime = cooking_time;
            this.IsHearted = is_hearted;
            this.RecipeImage = image;

            this.ImageBase64 = ConvertImageToBase64(image);
        }

        /// <summary>
        /// function converting image into string
        /// </summary>
        /// <param name="image"></param>
        /// <returns></returns>
        private string ConvertImageToBase64(Image image)
        {
            if (image == null) return null;

            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, new JpegEncoder());

                byte[] imageBytes = ms.ToArray();
                return Convert.ToBase64String(imageBytes);
            }
        }

        /// <summary>
        /// function restoring the image from string
        /// </summary>
        public void RestoreImageFromString()
        {
            if (string.IsNullOrEmpty(ImageBase64)) return;

            try
            {
                byte[] imageBytes = Convert.FromBase64String(ImageBase64);

                using (MemoryStream ms = new MemoryStream(imageBytes))
                {
                    RecipeImage = Image.Load(ms);

                    RecipeImage.Mutate(x => x
                        .AutoOrient()
                        .Resize(new ResizeOptions
                        {
                            Size = new SixLabors.ImageSharp.Size(169, 121),
                            Mode = ResizeMode.Crop
                        }));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to restore image from string: {ex.Message}");
                RecipeImage = null;
            }
        }

    }
}
