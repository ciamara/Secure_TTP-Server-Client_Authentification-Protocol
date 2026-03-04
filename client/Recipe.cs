using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SCS_client
{
    internal class Recipe
    {
        public Guid Id { get; set; }

        private String Title { get; set; }

        private String CookingTime { get; set; }

        private bool IsHearted { get; set; }

        public Recipe(String title, String cooking_time, bool is_hearted)
        {
            this.Id = Guid.NewGuid();
            this.Title = title;
            this.CookingTime = cooking_time;
            this.IsHearted = is_hearted;
        }

    }
}
