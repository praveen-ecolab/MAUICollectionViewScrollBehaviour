using System;
using ScrollBehaviourSample.Common;
using Newtonsoft.Json;

namespace ScrollBehaviourSample.Models
{
	[Obsolete("Do not use. Has been replaced by translation refactor.")]
	public class LocalizedText
    {
        #region JSON Properties
        [JsonProperty(LocalizedTextJSONPropertyMapper.LanguageCode)]
        public string LanguageCode
        {
            get;
            set;
        }

        [JsonProperty(LocalizedTextJSONPropertyMapper.Text)]
        public string Text
        {
            get;
            set;
        }

        [JsonProperty(LocalizedTextJSONPropertyMapper.TextId)]
        public string TextId { get; set; }

		#endregion
	}
}