using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

using SixLabors.ImageSharp;

namespace SCS_client
{
    public class Recipe
    {
        public Guid Id { get; set; }

        public String Title { get; set; }

        public String CookingTime { get; set; }

        public bool IsHearted { get; set; }

        public Image RecipeImage { get; set; }

        public Recipe(String title, String cooking_time, bool is_hearted, Image image)
        {
            this.Id = Guid.NewGuid();
            this.Title = title;
            this.CookingTime = cooking_time;
            this.IsHearted = is_hearted;
            this.RecipeImage = image;
        }

    }
}
