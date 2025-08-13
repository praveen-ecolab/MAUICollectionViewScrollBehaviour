using System;
using ScrollBehaviourSample.Common;
using Newtonsoft.Json;

namespace ScrollBehaviourSample.Models
{
    public class QuantityOnHand 
    {
        
        [JsonProperty(ProductJSONPropertyMapper.RecommendedOnHandText)]
        public string RecommendedOnHandText
        { 
            get;
            set;
        }

        [JsonProperty(ProductJSONPropertyMapper.QuantityOnHandText)]
        public string QuantityOnHandText
        {
            get;
            set;
        }
        [JsonProperty(ProductJSONPropertyMapper.RecommendedOrder)]
        public string RecommendedOrder
        {
            get;
            set;
        }
    }

}
