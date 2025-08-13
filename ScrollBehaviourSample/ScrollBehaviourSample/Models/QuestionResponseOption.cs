using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using ScrollBehaviourSample.Common;


namespace ScrollBehaviourSample.Models
{
    public class QuestionResponseOption :BindableBase
    {
        #region JSON Properties
        [JsonProperty(ResponseOptionJSONPropertyMapper.ResponseKey)]
        public int ResponseKey
        {
            get;
            set;
        }

        [JsonProperty(ResponseOptionJSONPropertyMapper.ResponseCompliant)]
        public bool ResponseCompliant //TODO ; mark the compliance indicator based on this field instead of corrective actions
        {
            get;
            set;
        }

        [JsonProperty(ResponseOptionJSONPropertyMapper.ResponseType)]
        public ComplianceEnum ResponseType
        {
            get;
            set;
        }

        [JsonProperty(ResponseOptionJSONPropertyMapper.Sort)]
        public int Sort
        {
            get;
            set;
        }

        // [JsonProperty(ResponseOptionJSONPropertyMapper.CorrectiveActions)]
        // public List<CorrectiveAction> CorrectiveActions
        // {
        //     get;
        //     set;
        // }

        // [JsonProperty(ResponseOptionJSONPropertyMapper.RecommendedOrder)]
        // public List<CorrectiveAction> RecommendedOrder
        // {
        //     get;
        //     set;
        // }
        [JsonProperty(ResponseOptionJSONPropertyMapper.PhotoRequirement)]
        public string PhotoRequirement
        {
            get; set;
        }

        [JsonProperty(ResponseOptionJSONPropertyMapper.RangeLow)]
        public decimal? RangeLow { get; set; }

        [JsonProperty(ResponseOptionJSONPropertyMapper.RangeHigh)]
        public decimal? RangeHigh { get; set; }
        #endregion

        #region Non JSON properties

        [JsonIgnore]
        public int Key { get; set; }

        private string _text;
        [JsonIgnore]
        public string Text
        {
            get => _text;
            set => SetProperty(ref _text, value);
        } 
        
        [JsonIgnore]
        public int QuestionPK { get; set; }

        public int? ResponseTextId
        {
            get;
            set;
        }

		[JsonIgnore]
		public string ResponseText { get; set; }

        [JsonProperty(ResponseOptionJSONPropertyMapper.ResponseOptionText)]
        public string ResponseOptionText
        {
            get;
            set;
        }


        [JsonProperty(ResponseOptionJSONPropertyMapper.IsChild)]
        public bool IsChild { get; set; }

        [JsonProperty(ResponseOptionJSONPropertyMapper.TriggerQuestionID)]
        public int? TriggerQuestionID { get; set; }

        #endregion


        #region deprecated text properties

        [Obsolete("used only for maintaining format for checklist submission.")]
		[JsonProperty(ResponseOptionJSONPropertyMapper.Text)]
		public List<LocalizedText> LocalizedResponseText { get; set; }
        #region associate checklist only for associate checklist to trigger the workflow
        public int? WorkFlowId { get; set; }
        #endregion
        #endregion

    }
}
