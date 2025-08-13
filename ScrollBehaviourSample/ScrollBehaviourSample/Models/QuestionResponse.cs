using System;
using Newtonsoft.Json;
using ScrollBehaviourSample.Common;


namespace ScrollBehaviourSample.Models
{
    public class QuestionResponse : BindableBase
    {
        [JsonProperty(QuestionResponseJSONPropertyMapper.ResponseTimestamp)]
        public DateTime ResponseTimestamp
        {
            get;
            set;
        }
        [JsonProperty(QuestionResponseJSONPropertyMapper.ResponseUser)]
        public string ResponseUser
        {
            get;
            set;
        }

        [JsonProperty(QuestionResponseJSONPropertyMapper.ResponseValue)]
        public string ResponseValue
        {
            get;
            set;
        }

        [JsonProperty(QuestionResponseJSONPropertyMapper.ResponseValue2)]
        public string ResponseValue2
        {
            get;
            set;
        }

        [JsonProperty(QuestionResponseJSONPropertyMapper.ResponseKey)]
        public int ResponseKey
        {
            get;
            set;
        }

        [JsonProperty(QuestionResponseJSONPropertyMapper.SelectedFoodItem)]
        public string SelectedFoodItem
        {
            get;
            set;
        }

        [JsonProperty(QuestionResponseJSONPropertyMapper.SelectedFoodItemId)]
        public int SelectedFoodItemId
        {
            get;
            set;
        }

        [JsonProperty(QuestionResponseJSONPropertyMapper.ComplianceTemperatureLow)]
        public double? SelectedFoodComplianceTemperatureLow
        {
            get;
            set;
        }

        [JsonProperty(QuestionResponseJSONPropertyMapper.ComplianceTemperatureHigh)]
        public double? SelectedFoodComplianceTemperatureHigh
        {
            get;
            set;
        }

        [JsonProperty(QuestionResponseJSONPropertyMapper.PreferredTemperatureLow)]
        public double? SelectedFoodPreferredTemperatureLow
        {
            get;
            set;
        }

        [JsonProperty(QuestionResponseJSONPropertyMapper.PreferredTemperatureHigh)]
        public double? SelectedFoodPreferredTemperatureHigh
        {
            get;
            set;
        }

        [JsonProperty(QuestionResponseJSONPropertyMapper.SelectedFoodItemBluetoothThermometerUsed)]
		public bool SelectedFoodItemBluetoothThermometerUsed
		{
			get;
			set;
		}

        // [JsonProperty(QuestionResponseJSONPropertyMapper.CorrectiveActionResponse)]
        // public CorrectiveActionResponse CorrectiveActionResponse
        // {
        //     get;
        //     set;
        // }

        [JsonProperty(QuestionResponseJSONPropertyMapper.ResponseCompliant)]
        public bool? ResponseCompliant
        {
            get;
            set;
        }

        [JsonProperty(QuestionResponseJSONPropertyMapper.ResponseType)]
        public ComplianceEnum ResponseType
        {
            get;
            set;
        }

        [JsonIgnore]
        public int Key { get; set; }

        [JsonIgnore]
        public int QuestionPK { get; set; }

		[JsonIgnore]
        public DateTime SaveTemperatureQuestionTime { get; set; }

        private string _imageFileName;
        [JsonProperty(ChecklistQuestionJSONPropertyMapper.ImageFileName)]
        public string ImageFileName
        {
            get { return _imageFileName; }
            set
            {
                _imageFileName = value;
                RaisePropertyChanged(nameof(ImageFileName));
            }
        }
        public int? WorkflowId { get; set; }
        public string BatchNumber { get; set; }
        public int? BatchQuantity { get; set; }


        [JsonProperty(QuestionResponseJSONPropertyMapper.ComplianceTPMLow)]
        public double? ComplianceTPMLow
        {
            get;
            set;
        }

        [JsonProperty(QuestionResponseJSONPropertyMapper.ComplianceTPMHigh)]
        public double? ComplianceTPMHigh
        {
            get;
            set;
        }

        [JsonProperty(QuestionResponseJSONPropertyMapper.PreferredTPMLow)]
        public double? PreferredTPMLow
        {
            get;
            set;
        }

        [JsonProperty(QuestionResponseJSONPropertyMapper.PreferredTPMHigh)]
        public double? PreferredTPMHigh
        {
            get;
            set;
        }
        [JsonProperty(QuestionResponseJSONPropertyMapper.IsTriggerType)]
        public bool IsTriggerType
        {
            get;
            set;
        }

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.TriggerQuestionID)]
        public int? TriggerQuestionID
        {
            get;
            set;
        }
        
       
        public string PyrometerMode
        {
            get;
            set;
        }
    }
}
