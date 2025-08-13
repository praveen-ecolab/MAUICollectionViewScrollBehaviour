using ScrollBehaviourSample.Common;

using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace ScrollBehaviourSample.Models
{
    public class FoodItem : BindableBase
    {
		#region JSON Properties
		[JsonProperty(QuestionFoodItemJSONPropertyMapper.Id)]
        public int Id
        {
            get;
            set;
        }

        [JsonProperty(QuestionFoodItemJSONPropertyMapper.Type)]
        public string FoodItemType
        {
            get;
            set;
        }

        [JsonProperty(QuestionFoodItemJSONPropertyMapper.ComplianceTemperatureLow)]
        public double? ComplianceTemperatureLow
        {
            get;
            set;
        }

        [JsonProperty(QuestionFoodItemJSONPropertyMapper.ComplianceTemperatureHigh)]
        public double? ComplianceTemperatureHigh
        {
            get;
            set;
        }

        [JsonProperty(QuestionFoodItemJSONPropertyMapper.PreferredTemperatureLow)]
        public double? PreferredTemperatureLow
        {
            get;
            set;
        }

        [JsonProperty(QuestionFoodItemJSONPropertyMapper.PreferredTemperatureHigh)]
        public double? PreferredTemperatureHigh
        {
            get;
            set;
        }

  //      [JsonProperty(QuestionFoodItemJSONPropertyMapper.BatchWorkflow)]
  //      public List<BatchWorkflow> BatchWorkflows
		//{
		//	get;
		//	set;
		//}

        #endregion

        #region Non JSON properties

        [JsonIgnore]
        public int Key
        {
            get;
            set;
        }

        [JsonIgnore]
        public int QuestionPK
        {
            get;
            set;
        }

        [JsonIgnore]
        public string Text
        {
            get;
            set;
        }

		[JsonProperty(QuestionFoodItemJSONPropertyMapper.TextId)]
        public int? FoodItemTextId
        {
            get;
            set;
        }

        #endregion

		public override string ToString()
		{
			return Text;
		}


		#region deprecated text properties

		[Obsolete("used only for maintaining format for checklist submission.")]
		[JsonProperty(QuestionFoodItemJSONPropertyMapper.Text)]
		public List<LocalizedText> FoodItemText { get; set; }

        #endregion

        #region Batched tracebility and associate checklis
        public Guid BatchChildInstanceIdentifier { get; set; }
        public int? WorkFlowId { get; set; }

        [JsonProperty(QuestionFoodItemJSONPropertyMapper.TriggerQuestionID)]
        public int? TriggerQuestionID
        {
            get;
            set;
        }

        #endregion
    }
}
