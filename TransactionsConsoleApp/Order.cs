using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;


    
        public sealed class Order
        {

            [JsonPropertyName("pk")]
            public string PK { get; set; } = string.Empty;
            [JsonPropertyName("sk")]
            public string SK { get; set; } = string.Empty;


            public string ProductName { get; set; } = string.Empty;
        }


