using System;
using ScrollBehaviourSample.Common; 
using Newtonsoft.Json;


namespace ScrollBehaviourSample.Models
{
    public class Products : BindableBase
    {
        [JsonProperty(ProductJSONPropertyMapper.ProductKey)]
        public int ProductKey
        {
            get;
            set;
        }
        [JsonProperty(ProductJSONPropertyMapper.ProductSort)]
        public int? ProductSort
        {
            get;
            set;
        }
        [JsonProperty(ProductJSONPropertyMapper.ProductType)]
        public int? ProductType
        {
            get;
            set;
        }
        [JsonProperty(ProductJSONPropertyMapper.ListQuestionKey)]
        public int? ListQuestionKey
        {
            get;
            set;
        }
        [JsonProperty(ProductJSONPropertyMapper.ProductTextId)]
        public int ProductTextId
        {
            get;
            set;
        }
        [JsonProperty(ProductJSONPropertyMapper.SKUTextName)]
        public string SKUTextName
        {
            get;
            set;
        }
        [JsonProperty(ProductJSONPropertyMapper.UnitofMeasureText)]
        public string UnitofMeasureText
        {
            get;
            set;
        }

        [JsonProperty(ProductJSONPropertyMapper.RecommendedOnHandText)]
        public string RecommendedOnHandText
        {
            get;
            set;
        }

        [JsonProperty(ProductJSONPropertyMapper.IsCritical)]
        public bool? IsCritical
        {
            get;
            set;
        }
        [JsonProperty(ProductJSONPropertyMapper.DateTime)]
        public DateTime DateTime
        {
            get;
            set;
        }

        private bool _isAnswered;

        [JsonIgnore]
        public bool IsAnswered
        {
            get { return _isAnswered; }
            set { _isAnswered = value; RaisePropertyChanged(nameof(IsAnswered)); }
        }

        private bool _isReadOnly;

        [JsonIgnore]
        public bool IsReadOnly
        {
            get{ return _isReadOnly; }
            set{ _isReadOnly = value; RaisePropertyChanged(nameof(IsReadOnly)); }
        }

        private int _quantityOnHand;
        [JsonIgnore]
        public int QuantityOnHand
        {
            get { return _quantityOnHand; }
            set { _quantityOnHand = value; RaisePropertyChanged(nameof(_quantityOnHand)); }
        }

        private string recommendedOrder;
        [JsonProperty(ProductJSONPropertyMapper.RecommendedOrder)]
        public string RecommendedOrder
        {
            get { return recommendedOrder; }
            set { recommendedOrder = value; RaisePropertyChanged(nameof(RecommendedOrder)); }
        }

        private string _singleLineText;
        [JsonIgnore]
        public string SingleLineText
        {
            get
            {
                return _singleLineText;
            }
            set
            {
                _singleLineText = value;
                RaisePropertyChanged(nameof(SingleLineText));
            }
        }
        [JsonIgnore]
        public string ProductText
        {
            get;
            set;
        }

        public override string ToString()
        {
            return ProductText;
        }
    }
}
