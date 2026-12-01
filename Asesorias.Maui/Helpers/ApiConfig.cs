using System;
using System.Collections.Generic;
using System.Text;

namespace Asesorias.Maui.Helpers
{
    public static class ApiConfig
    {
        public const string HttpClientName = "AsesoriasAPI";

        public static string BaseUrl
        {
            get
            {
                return "https://localhost:44319/";
            }
        }
    }
}
