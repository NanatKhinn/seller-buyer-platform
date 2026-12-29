using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SellerBuyerPlatform
{
    class Artwork
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string ArtistName { get; set; } = "";
        public decimal Price { get; set; }
        public bool IsSold { get; set; }
    }
}
