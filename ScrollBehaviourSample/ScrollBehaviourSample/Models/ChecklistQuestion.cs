using ScrollBehaviourSample.Common;
using Newtonsoft.Json; 
using commonAlias = ScrollBehaviourSample.Common;

namespace ScrollBehaviourSample.Models
{
    public class ChecklistQuestion : BindableBase
    {
        #region JSON Properties

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.Id)]
        public int Id
        {
            get;
            set;
        }
        [JsonProperty(ChecklistQuestionJSONPropertyMapper.QuestionKey)]
        public int QuestionKey
        {
            get;
            set;
        }
        private string _questionType;
        [JsonProperty(ChecklistQuestionJSONPropertyMapper.QuestionType)]
        public string QuestionType
        {
            get { return _questionType; }
            set
            {
                SetProperty(ref _questionType, value);
            }
        }

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.IsRequired)]
        public bool IsRequired
        {
            get;
            set;
        }

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.AllowNAFoodItemFlag)]
        public bool AllowNAFoodItemFlag
        {
            get;
            set;
        }

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.RandomizeFoodItemsFlag)]
        public bool RandomizeFoodItemsFlag
        {
            get;
            set;
        }

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.QuestionTrainingType)]
        public string QuestionTrainingType
        {
            get;
            set;
        }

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
        [JsonProperty(ProductJSONPropertyMapper.ProductTextId)]
        public int ProductTextId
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
        [JsonProperty(ProductJSONPropertyMapper.SKUTextName)]
        public string SKUTextName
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
        [JsonProperty(ProductJSONPropertyMapper.QuantityOnHandText)]
        public string QuantityOnHandText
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
        [JsonProperty(ChecklistQuestionJSONPropertyMapper.Products)]
        public List<Products> Products
        {
            get;
            set;
        }

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.FoodItems)]
        public List<FoodItem> FoodItems
        {
            get;
            set;
        }

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.SKU)]
        public List<SKU> SKU
        {
            get;
            set;
        }
        [JsonProperty(ChecklistQuestionJSONPropertyMapper.ExcludeBluetoothMetrics)]
        public bool ExcludeBluetoothMetrics
        {
            get;
            set;
        }
        [JsonProperty(ChecklistQuestionJSONPropertyMapper.DateAndTimeFormat)]
        public int? DateAndTimeFormat

        {
            get;
            set;
        }

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.ResponseScored)]
        public bool? ResponseScored
        {
            get;
            set;
        }

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.UserComments)]
        public UserComments UserComments { get; set; }

        private List<QuestionResponseOption> _responseOptions;
        [JsonProperty(ChecklistQuestionJSONPropertyMapper.ResponseOptions)]
        public List<QuestionResponseOption> ResponseOptions
        {
            get { return _responseOptions; }
            set { _responseOptions = value; RaisePropertyChanged(nameof(ResponseOptions)); }
        }

        private List<QuantityOnHand> _quantityOnHand;
        [JsonProperty(ChecklistQuestionJSONPropertyMapper.QuantityOnHand)]
        public List<QuantityOnHand> QuantityOnHand
        {
            get { return _quantityOnHand; }
            set { _quantityOnHand = value; RaisePropertyChanged(nameof(QuantityOnHand)); }
        }

        private List<QuestionResponse> _questionResponses;

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.QuestionResponses)]
        public List<QuestionResponse> QuestionResponses
        {
            get { return _questionResponses; }
            set
            {
                _questionResponses = value;
                RaisePropertyChanged(nameof(QuestionResponses));
            }
        }

        private List<Tags> _tags;
        [JsonProperty(ChecklistQuestionJSONPropertyMapper.Tags)]
        public List<Tags> Tags
        {
            get { return _tags; }
            set
            {

                SetProperty(ref _tags, value);
            }
        }


        private string _photoRequirement;

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.PhotoRequirement)]
        public string PhotoRequirement
        {
            get { return _photoRequirement; }
            set
            {
                SetProperty(ref _photoRequirement, value);
                RaisePropertyChanged(nameof(QuestionAndResponPhotoRequirement));
                RaisePropertyChanged(nameof(TakePhotoText));
                RaisePropertyChanged(nameof(IsQuestionRequiredTextVisible));
            }
        }

        public string Text
        {
            get;
            set;
        }

        private string _unitOfMeasurePlaceholderText;
        public string UnitOfMeasurePlaceholderText
        {
            get
            {
                return _unitOfMeasurePlaceholderText = "QUANTITY_ON_HAND_IN" + " " + UnitofMeasureText;
            }
            set
            {
                _unitOfMeasurePlaceholderText = value;
                RaisePropertyChanged(nameof(UnitOfMeasurePlaceholderText));
            }
        }
        public int? TrainingId { get; set; }
        public string TrainingName { get; set; }
        public string TrainingDescription { get; set; }
        public string TrainingUrl { get; set; }

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.QuestionSort)]
        public int QuestionSort
        {
            get; set;
        }

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.ObservedQuestions)]
        public int? ObservedQuestions
        {
            get; set;
        }

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.MinimumPreferred)]
        public int? MinimumPreferred
        {
            get; set;
        }

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.AddResponseInTitle)]
        public bool AddResponseInTitle
        {
            get; set;
        }

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.EnableClearQuestionFlag)]
        public bool IsClearQuestionEnabled
        {
            get { return _isClearQuestionEnabled; }
            set { _isClearQuestionEnabled = value; RaisePropertyChanged(nameof(IsClearQuestionEnabled)); }
        }

        [JsonIgnore]
        public bool IsPnPEnabledAndPermissionAvailable
        {
            get
            {
                return EnableLabelPrintFlag && IsPrintLabelPermissionAvailble;
            }
        }

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.EnableLabelPrintFlag)]
        public bool EnableLabelPrintFlag
        {
            get { return _enableLabelPrintFlag; }
            set
            {
                _enableLabelPrintFlag = value;
                RaisePropertyChanged(nameof(EnableLabelPrintFlag));
                RaisePropertyChanged(nameof(IsPnPEnabledAndPermissionAvailable));
            }
        }

        /// <summary>
        /// IsNotHistoryChecklist is used to disable Enable Print Label option for history checklist
        /// </summary>
        [JsonIgnore]
        public bool IsNotHistoryChecklist
        {
            get { return _isNotHistoryChecklist; }
            set
            {
                _isNotHistoryChecklist = value;
                RaisePropertyChanged(nameof(IsNotHistoryChecklist));
                RaisePropertyChanged(nameof(IsPnPEnabled));
                RaisePropertyChanged(nameof(IsQuestionRequiredTextVisible));
            }
        }

        [JsonIgnore]
        public bool IsPrintLabelPermissionAvailble
        {
            get
            {
                // if (!string.IsNullOrEmpty(Settings.PnPRole) && (Settings.PnPRole.ToLower() == AppConfig.ServiceConfig.PnPRole.ToLower()))
                //     return true;
                // else
                    return false;
            }


        }
        #endregion

        #region JSON Ignore Properties
        private bool _isReadOnly;
        private bool _isChoiceYesNoReadOnly = false;
        private bool? _isCompliant;
        private bool _isAnswered;
        private bool? _button1StyleFlag;
        private bool? _button2StyleFlag;
        private bool? _button3StyleFlag;
        private QuestionResponseOption _selectedChoiceResponse;
        private FoodItem _selectedChoiceFood;
        private decimal _selectedTemperature;
        private string _selectedFood;
        private bool _isBluetoothTemperature;
        private bool _isNoProductAvailable;
        private string _singleLineText;
        private string _responsePhotoRequirement = "None";
        private bool _isPhotoButtonVisible;
        private bool _isCommentSectionVisible;
        private bool _activeFlag = true;
        private bool? _locationActiveFlag;
        private DateTime _effectiveDateTime;
        private DateTime _expirationDateTime;
        private DateTime? _startDate;
        private DateTime? _endDate;
        private DateTime? _locationStartDate;
        private DateTime? _locationEndDate;
        private decimal? _rangeLow;
        private decimal? _rangeHigh;
        private bool? _noMinimum = false;
        private bool? _noMaximum = false;
        private decimal? _sliderValue;
        private string _numericalRangeValue;
        private int _clearQuestionIconSelector = 3;
        private bool _isClearQuestionEnabled;
        private bool _enableLabelPrintFlag;
        private bool _isNotHistoryChecklist = true;
        private bool _isQuestionSelectedToClear;
        private decimal? _inventoryTextValue;
        private string _recommendedOrder;
        decimal _selectedTPMValue;
        bool _isBluetoothTPMValue;
        private bool _isPhotoButtonVisibleForHistoryAutorespCheck;
        private bool _isPlaceHolderVisible;
        private string _displayTime;
        private bool _timePickerPlaceHolder;


        public bool? IsCompliant
        {
            get { return _isCompliant; }
#if IOS
            set { _isCompliant = value; RaisePropertyChanged(nameof(IsCompliant)); }
#elif ANDROID
            set
            {
                if (QuestionType != ChecklistQuestionType.Temperature && QuestionType != ChecklistQuestionType.AutoAdvanceTemperature)
                {
                    if (QuestionType == ChecklistQuestionType.QRCode || QuestionType == ChecklistQuestionType.TextEntry)
                    {
                        Compliance = ComplianceEnum.NotAnswered;
                    }
                    else
                    {
                        if (value.HasValue)
                        {
                        if (value == true)
                        {
                            Compliance = ComplianceEnum.InCompliance;
                        }
                        else
                        {
                            Compliance = ComplianceEnum.OutOfCompliance;
                        }
                    }
                    else
                    {
                        Compliance = ComplianceEnum.NotAnswered;
                    }
                    }
                }

                _isCompliant = value;
                RaisePropertyChanged(nameof(IsCompliant));
            }
#endif
        }


        [JsonIgnore]
        public string RecommendedOrder
        {
            get
            {
                return _recommendedOrder;
            }
            set { _recommendedOrder = value; RaisePropertyChanged(nameof(RecommendedOrder)); }
        }

        [JsonIgnore]
        public bool IsAnswered
        {
            get { return _isAnswered; }
            set { _isAnswered = value; RaisePropertyChanged(nameof(IsAnswered)); RaisePropertyChanged(nameof(IsQuestionRequiredTextVisible)); }
        }

        [JsonIgnore]
        public bool IsPlaceHolderVisible
        {
            get { return _isPlaceHolderVisible; }
            set { _isPlaceHolderVisible = value; RaisePropertyChanged(nameof(IsPlaceHolderVisible)); }
        }

        [JsonIgnore]
        public bool TimePickerPlaceHolder
        {
            get { return _timePickerPlaceHolder; }
            set { _timePickerPlaceHolder = value; RaisePropertyChanged(nameof(TimePickerPlaceHolder)); }
        }
        [JsonIgnore]
        public string DisplayTime
        {
            get { return _displayTime; }
            set
            {
                _displayTime = value;
                SetProperty(ref _displayTime, value);
                RaisePropertyChanged(nameof(DisplayTime));

            }
        }
        [JsonIgnore]
        private string _displayDate;
        public string DisplayDate
        {
            get { return _displayDate; }
            set
            {
                _displayDate = value;
                SetProperty(ref _displayDate, value);
                RaisePropertyChanged(nameof(DisplayDate));

            }
        }

        //if ActiveFlag=false then  IsQuestionNotAvailable=true
        //NOTE:only this field alone doesn't determine question not available
        public bool ActiveFlag
        {
            get { return _activeFlag; }
            set
            {
                SetProperty(ref _activeFlag, value);
                RaisePropertyChanged(nameof(IsQNAOptionAvailable));
                RaisePropertyChanged(nameof(IsQuestionNotAvailable));
                RaisePropertyChanged(nameof(IsQuestionRequiredTextVisible));
            }
        }

        //if LocationActiveFlag = True then IsQuestionNotAvailable=True
        //if LocationActiveFlag= false or null  then IsQuestionNotAvailable=false
        //NOTE:only this field alone doesn't determine question not available
        public bool? LocationActiveFlag
        {
            get
            {
                return _locationActiveFlag;
            }
            set
            {
                SetProperty(ref _locationActiveFlag, value);
                RaisePropertyChanged(nameof(IsQuestionNotAvailable));
                RaisePropertyChanged(nameof(IsQuestionRequiredTextVisible));
            }
        }

        //below parameter is required INCIDENT 149605
        public bool IsQuestionNotAvailable
        {
            get
            {
                return !ActiveFlag && IsWithinQNAEnabledDateRage && IsQNAOnceOrAlways;
            }
            set
            {
                IsQuestionNotAvailableServer = value;
                RaisePropertyChanged(nameof(IsQuestionRequiredTextVisible));
            }
        }

        public bool IsQuestionRequiredTextVisible
        {
            get
            {
                if (IsNotHistoryChecklist)
                {
                    if (((bool)IsQuestionNotAvailable))
                        return false;

                    if (IsRequired)
                    {
                        if (!(bool)IsAnswered)
                            return true;
                        else
                            if ((PhotoRequirement != null && PhotoRequirement.Equals(Common.PhotoRequirement.Required.ToString()) || QuestionAndResponPhotoRequirement.Equals(Common.PhotoRequirement.Required.ToString())) && !(bool)IsPhotoTaken)
                            return true;
                    }
                    else
                    {
                        if ((bool)IsAnswered)
                        {
                            if (PhotoRequirement != null && PhotoRequirement.Equals(Common.PhotoRequirement.Required.ToString()) && !(bool)IsPhotoTaken)
                                return true;
                        }
                    }
                    return false;
                }
                return false;
            }
        }

        [JsonIgnore]
        public bool IsQuestionNotAvailableServer
        {
            get;
            set;
        }


        [JsonIgnore]
        public bool IsQNAOnceOrAlways
        {
            get
            {
                return LocationActiveFlag == true
                     && (((LocationStartDate == null || DateTime.Now >= LocationStartDate) && (LocationEndDate == null || DateTime.Now <= LocationEndDate))
                     || ((LocationStartDate == null || LocationStartDate >= ChecklistEffectiveDateTime) && (LocationEndDate == null || LocationEndDate <= ChecklistExpirationDateTime)));
            }
        }

        [JsonIgnore]
        public bool IsWithinQNAEnabledDateRage
        {
            get
            {
                return (StartDate == null && EndDate == null)
                    || (DateTime.Now.Date >= StartDate?.Date && DateTime.Now.Date <= EndDate?.Date);
            }
        }

        [JsonIgnore]
        public DateTime ChecklistEffectiveDateTime
        {
            get
            {
                return _effectiveDateTime;
            }

            set
            {
                _effectiveDateTime = value;
                RaisePropertyChanged(nameof(IsQuestionNotAvailable));
                RaisePropertyChanged(nameof(IsQNAOptionAvailable));
                RaisePropertyChanged(nameof(IsQuestionRequiredTextVisible));
            }
        }

        [JsonIgnore]
        public DateTime ChecklistExpirationDateTime
        {
            get
            {
                return _expirationDateTime;
            }

            set
            {
                _expirationDateTime = value;
                RaisePropertyChanged(nameof(IsQuestionNotAvailable));
                RaisePropertyChanged(nameof(IsQuestionRequiredTextVisible));
            }
        }

        public DateTime? StartDate
        {
            get { return _startDate; }
            set
            {
                _startDate = value;
                RaisePropertyChanged(nameof(IsQNAOptionAvailable));
            }
        }

        public DateTime? EndDate
        {
            get { return _endDate; }
            set
            {
                _endDate = value;
                RaisePropertyChanged(nameof(IsQNAOptionAvailable));
            }
        }

        public DateTime? LocationStartDate
        {
            get { return _locationStartDate; }
            set
            {
                _locationStartDate = value;
                RaisePropertyChanged(nameof(IsQuestionNotAvailable));
                RaisePropertyChanged(nameof(IsQuestionRequiredTextVisible));
            }
        }

        public DateTime? LocationEndDate
        {
            get { return _locationEndDate; }
            set
            {
                _locationEndDate = value;
                RaisePropertyChanged(nameof(IsQuestionNotAvailable));
                RaisePropertyChanged(nameof(IsQuestionRequiredTextVisible));
            }
        }

        [JsonIgnore]
        public bool? Button1StyleFlag
        {
            get
            {
                return _button1StyleFlag;
            }

            set
            {
                _button1StyleFlag = value;
                RaisePropertyChanged(nameof(Button1StyleFlag));
            }
        }

        [JsonIgnore]
        public bool? Button2StyleFlag
        {
            get
            {
                return _button2StyleFlag;
            }

            set
            {
                _button2StyleFlag = value;
                RaisePropertyChanged(nameof(Button2StyleFlag));
            }
        }
        [JsonIgnore]
        public bool? Button3StyleFlag
        {
            get
            {
                return _button3StyleFlag;
            }

            set
            {
                _button3StyleFlag = value;
                RaisePropertyChanged(nameof(Button3StyleFlag));
            }
        }


        [JsonIgnore]
        public QuestionResponseOption SelectedChoiceResponse
        {
            get { return _selectedChoiceResponse; }
            set
            {

                if (value != _selectedChoiceResponse)
                {
#if IOS
                    SetProperty(ref _selectedChoiceResponse, value);
#else
                    if ((value == null && IsTriggerType) || (value == null && !IsQuestionSelectedToClear))
                    {
                        //Dont do any action
                    }
                    else
                    {

                        _selectedChoiceResponse = value;

                    }
                    RaisePropertyChanged(nameof(SelectedChoiceResponse));

#endif


                }
            }
        }

        [JsonIgnore]
        public bool IsPnPEnabled
        {
            get
            {
                return ((SelectedChoiceFood != null && SelectedChoiceFood.Id != 0 && SelectedChoiceFood.Id != -200)
                    || (SelectedFood != null && SelectedFood != "NO_PRODUCT_AVAILABLE")) && IsNotHistoryChecklist;
            }
        }

        [JsonIgnore]
        public FoodItem SelectedChoiceFood
        {
            get
            {
                return _selectedChoiceFood;
            }

            set
            {
                if (value != _selectedChoiceFood)
                {
                    if ((value == null && IsTriggerType) || (value == null && !IsQuestionSelectedToClear))
                    {
                        //Dont do any action
                    }
                    else
                    {
                        _selectedChoiceFood = value;
                    }
                    RaisePropertyChanged(nameof(SelectedChoiceFood));
                    RaisePropertyChanged(nameof(IsYesNoPanelInChoiceYesNoTypeEnabled));
                    RaisePropertyChanged(nameof(IsYesNoChoiceInputTransparent));
                    RaisePropertyChanged(nameof(IsPnPEnabled));
                }
            }
        }
        public decimal? InventoryTextValue
        {
            get
            {
                return _inventoryTextValue;
            }
            set
            {
                _inventoryTextValue = value;
                RaisePropertyChanged(nameof(InventoryTextValue));
            }
        }

        [JsonIgnore]
        public decimal SelectedTemperature
        {
            get
            {
                return _selectedTemperature;
            }

            set
            {
                _selectedTemperature = value;
                RaisePropertyChanged(nameof(SelectedTemperature));
            }
        }

        [JsonIgnore]
        public int ClearQuestionIconSelector
        {
            get { return _clearQuestionIconSelector; }
            set { _clearQuestionIconSelector = value; RaisePropertyChanged(nameof(ClearQuestionIconSelector)); }
        }

        [JsonIgnore]
        public bool IsQuestionSelectedToClear
        {
            get { return _isQuestionSelectedToClear; }
            set { _isQuestionSelectedToClear = value; RaisePropertyChanged(nameof(IsQuestionSelectedToClear)); }
        }

        public decimal? RangeLow
        {
            get
            {
                return _rangeLow;
            }
            set
            {
                SetProperty(ref _rangeLow, value);
            }
        }

        public decimal? RangeHigh
        {
            get
            {
                return _rangeHigh;
            }
            set
            {
                SetProperty(ref _rangeHigh, value);
            }
        }

        public bool? NoMinimum
        {
            get
            {
                return _noMinimum;
            }
            set
            {
                SetProperty(ref _noMinimum, value);
            }
        }

        public bool? NoMaximum
        {
            get
            {
                return _noMaximum;
            }
            set
            {
                SetProperty(ref _noMaximum, value);
            }
        }

        [JsonIgnore]
        public string SelectedFood
        {
            get
            {
                return _selectedFood;
            }

            set
            {
                _selectedFood = value;
                RaisePropertyChanged(nameof(SelectedFood));
                RaisePropertyChanged(nameof(IsPnPEnabled));
            }
        }

        [JsonIgnore]
        public bool IsBluetoothTemperature
        {
            get
            {
                return _isBluetoothTemperature;
            }
            set
            {
                _isBluetoothTemperature = value;
                RaisePropertyChanged(nameof(IsBluetoothTemperature));
            }
        }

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
                RaisePropertyChanged(nameof(TextLengthDisplay));

            }
        }
         [JsonIgnore]
          public string TextLengthDisplay => $"{SingleLineText?.Length ?? 0}/500";

        [JsonIgnore]
        public bool IsNoProductAvailable
        {
            get
            {
                return _isNoProductAvailable;
            }
            set
            {
                _isNoProductAvailable = value;
                RaisePropertyChanged(nameof(IsNoProductAvailable));
            }
        }

        [JsonIgnore]
        public bool IsReadOnly
        {
            get
            {
                return _isReadOnly;
            }

            set
            {
                _isReadOnly = value;
                RaisePropertyChanged(nameof(IsReadOnly));
                if (CurrentPlatform != AppTargetPlatform.None)
                {
                    if (QuestionType == ChecklistQuestionType.YesNo || QuestionType == ChecklistQuestionType.AutoResponseComplianceYesNo || QuestionType == ChecklistQuestionType.AutoResponsePreferredYesNo || QuestionType == ChecklistQuestionType.Choice || QuestionType == ChecklistQuestionType.NumericalRange || QuestionType == ChecklistQuestionType.DateAndTime)                    {
                        RaisePropertyChanged(nameof(IsYesNoInputTransparent));
                        //This raise propery is required for style triggers to work. Please do not remove it.
                        RaisePropertyChanged(nameof(IsYesNoButtonEnabled));
                    }
                    else if (QuestionType == ChecklistQuestionType.ChoiceYesNo)
                    {
                        RaisePropertyChanged(nameof(IsYesNoChoiceInputTransparent));
                        RaisePropertyChanged(nameof(IsYesNoPanelInChoiceYesNoTypeEnabled));
                    }
                }
            }
        }



        [JsonIgnore]
        public bool IsChoiceYesNoReadOnly
        {
            get
            {
                return _isChoiceYesNoReadOnly;
            }

            set
            {
                _isChoiceYesNoReadOnly = value;
                RaisePropertyChanged(nameof(IsChoiceYesNoReadOnly));
            }
        }


        [JsonIgnore]
        public bool IsCommentSectionVisible
        {
            get
            {
                return _isCommentSectionVisible;
            }
            set
            {
                SetProperty(ref _isCommentSectionVisible, value);
                if (IsCommentSectionVisible)
                    RaisePropertyChanged(nameof(IsHelpIconVisible));
            }
        }

        [JsonIgnore]
        public bool IsPhotoButtonVisible
        {
            get
            {
                if (!IsNotHistoryChecklist)
                    return _isPhotoButtonVisible = false;
                if (IsReadOnly || IsPhotoQuestionCleared)
                {
                    //bleow conditions required to handle visibility of the take phot button
                    if ((QuestionType == ChecklistQuestionType.AutoResponseComplianceYesNo || QuestionType == ChecklistQuestionType.Choice || QuestionType == ChecklistQuestionType.ChoiceYesNo || QuestionType == ChecklistQuestionType.AutoResponsePreferredYesNo || QuestionType == ChecklistQuestionType.YesNo || QuestionType == ChecklistQuestionType.DateAndTime || QuestionType == ChecklistQuestionType.NumericalRange))
                    {
                        if (IsPhotoButtonVisibleForHistoryAutorespCheck)
                            return _isPhotoButtonVisible = false;
                        //else if(IsAnswered)
                        //    return _isPhotoButtonVisible = false;
                        else
                            return _isPhotoButtonVisible = true;
                    }

                    else
                    {

                        return _isPhotoButtonVisible = false;
                    }

                }
                //else if (QuestionType == ChecklistQuestionType.YesNo && IsAnswered && IsCompliant==false && PhotoRequirement!= ScrollBehaviourSample.Common.PhotoRequirement.Required.ToString())
                //    return _isPhotoButtonVisible = false;
                else
                    return _isPhotoButtonVisible = true;
            }
            set
            {
                SetProperty(ref _isPhotoButtonVisible, value);
            }
        }

        [JsonIgnore]
        public bool IsPhotoButtonVisibleForHistoryAutorespCheck
        {
            get
            {
                return _isPhotoButtonVisibleForHistoryAutorespCheck;
            }
            set
            {
                SetProperty(ref _isPhotoButtonVisibleForHistoryAutorespCheck, value);
            }
        }

        [JsonIgnore]
        private bool _isPhotoQuestionCleared;
        public bool IsPhotoQuestionCleared
        {
            get
            {
                return _isPhotoQuestionCleared;
            }
            set
            {
                SetProperty(ref _isPhotoQuestionCleared, value);
            }
        }

        [JsonIgnore]
        public decimal SliderValue
        {
            get
            {
                return _sliderValue ?? 0;
            }
            set
            {
                SetProperty(ref _sliderValue, value);
            }
        }

        [JsonIgnore]
        public bool IsSliderDragged { get; set; }
        public void InitializeSliderValue()
        {
            var low = (NoMinimum ?? false ? Constants.numericRangeLow : RangeLow) ?? 0;
            var high = (NoMaximum ?? false ? Constants.numericRangeHigh : RangeHigh) ?? 1;
            SliderValue = (low / 2) + (high / 2) + ((low % 2 + high % 2) / 2);
        }

        [JsonIgnore]
        public string NumericalRangeValue
        {
            get
            {
                return _numericalRangeValue;
            }
            set
            {
                SetProperty(ref _numericalRangeValue, value);
                RaisePropertyChanged(nameof(IsSliderValueSet));
            }
        }

        [JsonIgnore]
        public bool IsSliderValueSet
        {
            get
            {
                return string.IsNullOrEmpty(NumericalRangeValue);
            }
        }

        [JsonIgnore]
        public int Key { get; set; }

        [JsonIgnore]
        public string ChecklistInstanceId { get; set; }

        [JsonIgnore]
        public string LocalizedQuestionTrainingName
        {
            get;
            set;
        }
        [JsonIgnore]
        public string LocalizedQuestionTrainingDescription
        {
            get;
            set;
        }
        [JsonIgnore]
        public string LocalizedQuestionTrainingUrl
        {
            get;
            set;
        }

        //[JsonIgnore]
        public int QuestionTextId
        {
            get;
            set;
        }


        [JsonIgnore]
        public string HelpText
        {
            get;
            set;
        }

        //[JsonIgnore]
        public int? HelpTextId
        {
            get;
            set;
        }

        [JsonIgnore]
        public bool IsHelpTextAvailable
        {
            get
            {
                return !string.IsNullOrEmpty(HelpText);
            }
        }


        [JsonIgnore]
        public bool IsHelpIconVisible
        {
            get
            {
                if (IsCommentSectionVisible)
                    return false;
                else
                    return (IsHelpTextAvailable || IsTrainingAvailable);
            }
        }

        [JsonIgnore]
        public string Button1Text
        {
            get
            {
                return "Yes"; 
            }

        }



        private bool? _isReccomendedOnHand;
        [JsonIgnore]
        public bool? IsReccomendedOnHand
        {
            get
            {
                if (ResponseOptions != null && ResponseOptions.Count > 1)
                {
                    if (ResponseOptions[1].ResponseText != null)
                    {
                        return _isReccomendedOnHand == (int.Parse(ResponseOptions[1].ResponseText) >= int.Parse(RecommendedOnHandText));

                    }
                    else
                    {
                        return null;
                    }

                }
                return _isReccomendedOnHand;
            }
            set
            {
                _isReccomendedOnHand = value; RaisePropertyChanged(nameof(IsReccomendedOnHand));
            }
        }
        //restricting the length of text while displaying the button for YesNo Qn

        private string Button1TextLengthRestriction(string responseText)
        {
            int restrictCount = Constants.BUTTON_TEXT_LENGTH_RESTRICT_COUNT;
            var originalText = responseText;
            if (!string.IsNullOrWhiteSpace(originalText) && originalText.Length > restrictCount)
            {
                originalText = originalText.Remove(originalText.Length - (originalText.Length - restrictCount));
                originalText = originalText + "...";
                return originalText;
            }
            return originalText;
        }

        [JsonIgnore]
        public string Button2Text
        {
            get
            {
                return "No";
            }
        }
        [JsonIgnore]
        public string Button3Text
        {
            get
            {
                return "Maybe";
            }
        }

        [JsonIgnore]
        public bool IsButton2Visible
        {
            get
            {
                return !string.IsNullOrEmpty(Button2Text);
            }
        }
        [JsonIgnore]
        public bool IsButton3Visible
        {
            get
            {
                return !string.IsNullOrEmpty(Button3Text);
            }
        }

        //Button text is getting null value when initially loading ,so added nullchcek for button1Text : Bug 168204
        [JsonIgnore]
        public bool IsButton1Visible
        {
            get
            {
                return !string.IsNullOrEmpty(Button1Text);
            }
        }
        private ComplianceEnum compliance;

        public ComplianceEnum Compliance
        {
            get
            {
                return compliance;
            }
            set
            {
                SetProperty(ref compliance, value);
            }
        }


        [JsonIgnore]
        public string TakeTemperatureText
        {
            get { return "Take Temperature"; }
        }
        [JsonIgnore]
        public string TakePhotoText
        {
            get
            {
                if (QuestionAndResponPhotoRequirement.Equals(commonAlias.PhotoRequirement.Required.ToString()))
                {
                    return "QUESTION_BTN_TAKEPHOTO_REQUIRED";
                }
                else if (QuestionAndResponPhotoRequirement.Equals(commonAlias.PhotoRequirement.Optional.ToString()))
                {
                    return "QUESTION_BTN_TAKEPHOTO_OPTIONAL";
                }

                return string.Empty;
            }
        }

        private string photoLocalPath;

        [JsonIgnore]
        public string PhotoLocalPath
        {
            get { return photoLocalPath; }
            set
            {
                PhotoLocalPathView = value;
                photoLocalPath = value;
                RaisePropertyChanged(nameof(PhotoLocalPath));
                RaisePropertyChanged(nameof(IsPhotoTaken));
                RaisePropertyChanged(nameof(ShouldLoadPhotoFromLocal));
                RaisePropertyChanged(nameof(ShouldLoadPhotoFromBlob));
                RaisePropertyChanged(nameof(IsQuestionRequiredTextVisible));
            }
        }
        private string photoLocalPathView;

        [JsonIgnore]
        public string PhotoLocalPathView
        {
            get { return photoLocalPathView; }
            set
            {
                photoLocalPathView = Convert(value);
                RaisePropertyChanged(nameof(PhotoLocalPathView));
            }
        }

        [JsonIgnore]
        public bool IsPhotoTaken
        {
            get { return !string.IsNullOrEmpty(PhotoLocalPath); }
        }



        [JsonIgnore]
        public bool ShouldLoadPhotoFromLocal
        {

            get { return !string.IsNullOrEmpty(PhotoLocalPath) && !photoLocalPath.StartsWith("download://", StringComparison.OrdinalIgnoreCase); ; }
        }


        [JsonIgnore]
        public bool ShouldLoadPhotoFromBlob
        {

            get { return !string.IsNullOrEmpty(PhotoLocalPath) && photoLocalPath.StartsWith("download://", StringComparison.OrdinalIgnoreCase); ; }
        }


        private bool _isTakePhotoButtonEnabled;
        [JsonIgnore]
        public bool IsTakePhotoButtonEnabled
        {
            get
            {
                return _isTakePhotoButtonEnabled;
            }

            set
            {
                _isTakePhotoButtonEnabled = value;
                RaisePropertyChanged(nameof(IsTakePhotoButtonEnabled));
                RaisePropertyChanged(nameof(QuestionAndResponPhotoRequirement));
            }
        } 
        
        private string _choiceSelectHeader;
         [JsonIgnore]
        public string ChoiceSelectHeader
        {
            get
            {
                if (_choiceSelectHeader == null)
                {
                    return "CHECKLIST_CHOICE_SELECT_HEADER";
                }
                return _choiceSelectHeader;
            }
            set
            {
                SetProperty(ref _choiceSelectHeader, value);
            }
        }
        

        [JsonIgnore]
        public bool IsYesNoPanelInChoiceYesNoTypeEnabled
        {
            get
            {
                if ((SelectedChoiceFood == null || (SelectedChoiceFood != null && SelectedChoiceFood.Id == 0) || SelectedChoiceFood.Id == Constants.FOODITEM_NO_PRODUCT_AVAILABLE) ||
                    (IsCompliant != null && !(bool)IsCompliant) || IsReadOnly)
                    return false;
                else
                    return true;
            }
        }

        [JsonIgnore]
        public bool IsYesNoChoiceInputTransparent
        {
            get
            {
                if (SelectedChoiceFood != null)
                    return IsReadOnly;
                else
                    return !IsReadOnly;
            }
        }

        [JsonIgnore]
        public bool IsYesNoInputTransparent
        {
            get
            {
                return IsReadOnly;
            }
        }
        [JsonIgnore]
        public bool IsYesNoButtonEnabled
        {
            get
            {
                return !IsReadOnly;
            }
        }

        [JsonIgnore]
        public AppTargetPlatform CurrentPlatform { get; set; }


        [JsonIgnore]
        public bool IsTrainingAvailable
        {
            get { return TrainingId.HasValue; }
        }

        [JsonIgnore]
        public DateTime SaveTemperatureQuestionTime { get; set; }

        [JsonIgnore]
        public string ResponsePhotoRequirement
        {
            get { return _responsePhotoRequirement; }
            set
            {
                SetProperty(ref _responsePhotoRequirement, value);
                RaisePropertyChanged(nameof(QuestionAndResponPhotoRequirement));
                RaisePropertyChanged(nameof(TakePhotoText));
            }
        }

        [JsonIgnore]
        public string QuestionAndResponPhotoRequirement
        {
            get
            {
                var requirement = Common.PhotoRequirement.None.ToString();

                if (PhotoRequirement != null && (PhotoRequirement.Equals(Common.PhotoRequirement.Required.ToString())
                    || _responsePhotoRequirement.Equals(Common.PhotoRequirement.None.ToString())))
                {
                    requirement = PhotoRequirement;
                }
                else
                {
                    requirement = _responsePhotoRequirement;
                }

                return requirement;
            }
        }
        [JsonIgnore]
        public string DateAndTimeGridSelector
        {
            get
            {
                if (DateAndTimeFormat != null)
                    return DateAndTimeFormat.ToString();
                return string.Empty;
            }
        }


        [JsonIgnore]
        public bool IsQNAOptionAvailable
        {
            get
            {
                return !ActiveFlag
                    && IsWithinQNAEnabledDateRage && QuestionType != ChecklistQuestionType.ChemicalInventory;
            }
        }

        [JsonIgnore]
        public bool IsVisibleBatchFlowResponse
        {
            get
            {
                if (QuestionResponses == null || QuestionResponses.Count <= 0)
                    return false;
                else
                    return QuestionResponses.Any(qr => (qr.WorkflowId ?? 0) > 0);
            }
        }

        private string _batchNo;
        [JsonIgnore]
        public string BatchNo
        {

            get
            {
                return _batchNo;
            }

            set
            {
                _batchNo = value;
                RaisePropertyChanged(nameof(BatchNo));
                RaisePropertyChanged(nameof(IsVisibleBatchFlowResponse));
            }


        }

        private int? _batchQuantity;
        [JsonIgnore]
        public int? BatchQuantity
        {
            get
            {
                return _batchQuantity;
            }
            set
            {
                _batchQuantity = value;
                RaisePropertyChanged(nameof(BatchQuantity));
            }
        }
        [JsonIgnore]
        public string ProductText
        {
            get; set;
        }

        [JsonIgnore]
        public string TestOilText
        {
            get { return "CHECKLIST_BTN_TEST_OIL"; }
        }

        [JsonIgnore]
        public decimal SelectedTPMValue
        {
            get
            {
                return _selectedTPMValue;
            }

            set
            {
                _selectedTPMValue = value;
                RaisePropertyChanged(nameof(SelectedTPMValue));
            }
        }

        [JsonIgnore]
        public bool IsBluetoothTPMValue
        {
            get
            {
                return _isBluetoothTPMValue;
            }

            set
            {
                _isBluetoothTPMValue = value;
                RaisePropertyChanged(nameof(IsBluetoothTPMValue));
            }
        }

        bool _textFocused;
        public bool TextFocused
        {
            get
            {
                return _textFocused;
            }
            set
            {
                _textFocused = value;
                RaisePropertyChanged(nameof(TextFocused));
            }
        }

        bool _dataWedgeEnabled;
        public bool DataWedgeEnabled
        {
            get
            {
                return _dataWedgeEnabled;
            }
            set
            {
                _dataWedgeEnabled = value;
                RaisePropertyChanged(nameof(DataWedgeEnabled));
            }
        }

        [JsonIgnore]
        public bool IsParentHasChild
        {
            get
            {
                if (QuestionResponses == null || QuestionResponses.Count <= 0)
                    return false;
                else
                    return QuestionResponses.Any(qr => (qr.IsTriggerType));
            }
        }

        [JsonIgnore]
        public bool IsTriggerType
        {
            get
            {

                if (IsTriggerQuestion)
                {

                    return IsParentHasChild;
                }
                else
                {
                    if (IsChild)
                    {
                        if (IsLastChild == true)
                            return false;
                    }

                    return IsChild;
                }

            }
        }

        [JsonIgnore]
        public bool IsLastChild { get; set; }


        [JsonIgnore]
        public bool IsChildType
        {
            get
            {


                return IsChild;
            }
        }

        [JsonIgnore]
        public bool NotTriggerquestion
        {

            get
            {

                if (!IsChild && !IsTriggerQuestion)
                {
                    return false;
                }
                else if (IsTriggerQuestion)
                {
                    return false;
                }
                else
                {
                    return true;
                }

            }
        }

        [JsonIgnore]
        private bool _isTempButtonEnabled = true;
        public bool IsTempButtonEnabled
        {
            get
            {
                return _isTempButtonEnabled;
            }
            set
            {
                SetProperty(ref _isTempButtonEnabled, value);

            }
        }



        [JsonProperty(ChecklistQuestionJSONPropertyMapper.IsChild)]
        public bool IsChild { get; set; }

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.IsTriggerQuestion)]
        public bool IsTriggerQuestion { get; set; }

        [JsonProperty(ChecklistQuestionJSONPropertyMapper.TriggerQuestionID)]
        public int? TriggerQuestionID { get; set; }

        public decimal? EnteredTempValue { get; set; }
        #endregion

        #region deprecated text properties

        [Obsolete("used only for maintaining format for checklist submission.")]
        [JsonProperty(ChecklistQuestionJSONPropertyMapper.Text)]
        public List<LocalizedText> QuestionTexts { get; set; }

        [Obsolete("used only for maintaining format for checklist submission.")]
        [JsonProperty(ChecklistQuestionJSONPropertyMapper.QuestionTrainingNameText)]
        public List<LocalizedText> QuestionTrainingNameText { get; set; }

        [Obsolete("used only for maintaining format for checklist submission.")]
        [JsonProperty(ChecklistQuestionJSONPropertyMapper.QuestionTrainingDescriptionText)]
        public List<LocalizedText> QuestionTrainingDescriptionText { get; set; }

        [Obsolete("used only for maintaining format for checklist submission.")]
        [JsonProperty(ChecklistQuestionJSONPropertyMapper.QuestionTrainingUrls)]
        public List<LocalizedText> QuestionTrainingUrls { get; set; }

        [Obsolete("used only for maintaining format for checklist submission.")]
        [JsonProperty(ChecklistQuestionJSONPropertyMapper.HelpText)]
        public List<LocalizedText> QuestionHelpText { get; set; }

        #endregion
        private string Convert(string value)
        {
            if (value != null)
            {
                string commentPhotoPhysicalPath = value;
                
                //if (commentPhotoPhysicalPath.StartsWith("download://", StringComparison.OrdinalIgnoreCase))
                //{
                //    var checklistService = MauiAppCommonServicesModule.CommonServicesModuleContainer.GetService<IChecklistService>();
                //    return new StreamImageSource { Stream = token => { return checklistService.DownloadChecklistImage(commentPhotoPhysicalPath.Substring(11)); } };
                //}
                if (DeviceInfo.Current.Platform == DevicePlatform.Android)
                {
                    var fileName = Path.GetFileName(commentPhotoPhysicalPath);
                    var directory = Path.GetDirectoryName(commentPhotoPhysicalPath);
                    var thumbPath = Path.Combine(directory, fileName);
                    return thumbPath;
                }
                else if (DeviceInfo.Current.Platform == DevicePlatform.iOS)
                {
                    return value;
                }
            }

            return null;
        }
    }
}
