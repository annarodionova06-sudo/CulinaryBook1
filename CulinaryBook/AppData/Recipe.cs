using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CulinaryBook.AppData
{
    internal class Recipe
    {
        public string Image { get; set; }
        public string CurrentPhoto
        {
            get
            {
                if (String.IsNullOrEmpty(Image) || String.IsNullOrWhiteSpace(Image))
                {
                    return "/Images/picture.png";
                }
                else
                {
                    return "/Image/" + Image;
                }
            }
        }
            

    }
}
