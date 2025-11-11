using FancyIP.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FancyIP.Services
{
    internal class NetworkAdapterService
    {

        public static void GetNetworkInterfaces()
        {
            IPGlobalProperties.GetIPGlobalProperties();
        }
    }
}
