using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace FancyIP.Models
{
    public class FavouriteItem
    {
        public string? ShortName { get; set; }
        public bool IsInUse { get; set; }
        public string? IPAddress { get; set; }
    }
}
