using System;
using ScrollBehaviourSample.Common;
using Newtonsoft.Json;


namespace ScrollBehaviourSample.Models
{
    public class Tags:BindableBase
    {
        [JsonProperty(TagsJSONPropertyMapper.TagTextId)]
        public int TagTextId { get; set; }
        [JsonProperty(TagsJSONPropertyMapper.TagTypeId)]
        public int TagTypeId { get; set; }
        [JsonProperty(TagsJSONPropertyMapper.MappingId)]
        public int MappingId { get; set; }
        public string TagName { get; set; }
        public int? TriggerQuestionID { get; set; }
    }
}
