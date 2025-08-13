using System;
using ScrollBehaviourSample.Common;
using Newtonsoft.Json;


namespace ScrollBehaviourSample.Models
{
    public class SKU 
    {
        [JsonProperty(ProductJSONPropertyMapper.SKUTextName)]
        public string SKUTextName
        {
            get;
            set;
        }
    }
}
