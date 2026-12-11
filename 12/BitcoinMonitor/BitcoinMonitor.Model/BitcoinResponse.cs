using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace BitcoinMonitor.Model
{
    internal class BitcoinResponse
    {
        [JsonPropertyName("symbol")]
        public required string Symbol { get; set; }
        [JsonPropertyName("price")]
        public decimal price { get; set; }
    }
}
