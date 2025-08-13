namespace ScrollBehaviourSample.Common
{
    public static class ChecklistTypeJSONPropertyMapper
    {
        public const string ListType = "ListType";
        public const string IconUri = "IconUri";
        public const string IconUpdatedDateTime = "IconUpdatedDateTime";
    }

    public static class FSAReportJSONPropertyMapper
    {
        public const string FSAFailedDepartments = "FailedDepartments";
        public const string FSAMissedQuestions = "MissedQuestions";
    }

    public static class FSAFailedDepartmentsJSONMapper
    {
        public const string DepartmentName = "DepartmentName";
        public const string ColorKey = "ColorKey";
        public const string DayMonth = "DayMonth";
        public const string NameKey = "NameKey";
        public const string Name = "Name";
        public const string ServiceLocationId = "ServiceLocationId";
    }

    public static class FSAMissedQuestionsJSONMapper
    {
        public const string DepartmentName = "DepartmentName";
        public const string QuestionNumber = "QuestionNumber";
        public const string QuestionNumberText = "QuestionNumberText";
        public const string QuestionText = "QuestionText";
        public const string ExceptionCount = "ExceptionCount";
        public const string ServiceLocationId = "ServiceLocationId";
    }

    public static class ChecklistJSONPropertyMapper
    {
        public const string ListKey = "ListKey";
        public const string Name = "ListNameText";
        public const string ListType = "ListType";
        public const string ListRole = "ListRole";
        public const string LocationIdentifier = "LocationIdentifier";
        public const string LocationNumber = "LocationNumber";
        public const string ListArea = "ListAreaText";
        public const string ListAreaName = "ListAreaName";
        public const string InstanceIdentifier = "InstanceIdentifier";
        public const string PriorInstanceIdentifier = "PriorInstanceIdentifier";
        public const string EffectiveDateTime = "EffectiveDate";
        //Mapped API EffectiveDateTime (History Checklist Reports Start Time) to HistoryEffectiveDateTime.
        public const string HistoryEffectiveDateTime = "EffectiveDateTime";
        public const string ExpirationDateTime = "ExpirationTime";
        public const string EffectiveDuration = "EffectiveDuration";
        public const string IsOptional = "IsOptional";
        public const string Questions = "Questions";
        public const string UserComments = "UserComments";
        public const string SubmissionStatus = "SubmissionStatus";
        public const string SubmittedDeviceTime = "SubmittedDeviceTime";
        public const string SubmittedServerTime = "SubmittedServerTime";
        public const string ExpirationStatus = "ExpirationStatus";
        public const string State = "State";
        //public const string ExpirationDate = "ExpirationDate";
        public const string OpenForEditTime = "OpenForEditTime";
        public const string OpenForEditUser = "OpenForEditUser";
        public const string SubmittedBy = "SubmittedBy";
        public const string DeviceId = "DeviceId";
        public const string StorageURL = "StorageURL";
        public const string CompletionPercent = "CompletionPercent";
        public const string CompliancePercent = "CompliancePercent";
        public const string ScheduleRecurrenceType = "ScheduleRecurrenceType";
        public const string FirstStartTime = "EffectiveTime";
        public const string LastStartTime = "LastStartTime";
        public const string DayRecurrence = "DayRecurrence";
        public const string HourRecurrence = "HourRecurrence";
        public const string CompletionDateTime = "CompletionDateTime";
        public const string ListDescriptionText = "ListDescriptionText";
        public const string AssociatedMasterChecklistIdentifier = "AssociatedMasterChecklistIdentifier";
        public const string BatchParentChecklistIdentifier = "BatchParentChecklistIdentifier";
        public const string BatchWorkflowAction = "BatchWorkflowAction";
        public const string ListAreaKey = "ListAreaKey";
        public const string BatchNumber = "BatchName";
        public const string BatchQuantity = "Quantity";
        public const string ListTypeText = "ListTypeText";
        public const string ComplianceStatus = "ComplianceStatus";
        public const string ListReviews = "ListReviews";
        public const string MaximumDailyRecurrence = "MaximumDailyRecurrence";
        public const string MinimumRequiredRecurring = "MinimumRequiredRecurring";
        public const string ListNameAltered = "ListNameAltered";
        public const string DisplayExpiryAlert = "DisplayExpiryAlert";
        public const string ExpiryAlert = "ExpiryAlert";
        public const string AlteredListName = "AlteredListName";
        public const string RtmDetails = "RtmDetails";
        public const string ProductName = "ProductName";
        public const string SKU = "SKU";
        public const string QuantityOnHand = "QuantityOnHand";
        public const string RecommendedOrder = "RecommendedOnHand";
        public const string FullName = "FullName";
        public const string QuestionResponseTextId = "QuestionResponseTextId";
        public const string QuestionResponseValue = "QuestionResponseValue";
        public const string QuestionFoodItemTextId = "QuestionFoodItemTextId";
        public const string TriggerQuestions = "TriggerQuestions";
        public const string Tags = "Tags";
    }

    public static class ListReviewJSONPropertyMapper
    {
        public const string ReviewerName = "ReviewerName";
        public const string ReviewedDate = "ReviewedDate";
        public const string InstanceIdentifier = "InstanceIdentifier";
        public const string Comment = "Comment";
    }

    public static class ExpiryAleryJSONPropertyMapper
    {
        public const string ExpiryAlertOrdinal = "ExpiryAlertOrdinal";
        public const string ExpiryAlertLeadTime = "ExpiryAlertLeadTime";
    }

    public static class ChecklistReviewJSONPropertyMapper
    {
        public const string ChecklistReviews = "ChecklistReviews";
    }

    [System.Obsolete("Do not use. Has been replaced by translation refactor.")]
    public static class LocalizedTextJSONPropertyMapper
    {
        public const string LanguageCode = "LanguageCode";
        public const string Text = "Text";
        public const string TextId = "TextId";
    }

    public static class TriggerQuestionJSONPropertyMapper
    {
        public const string TriggerQuestionKey = "TriggerQuestionID";
        public const string ResponseKey = "ParentResponseKey";
        public const string ChildQuestionKey = "ChildQuestionKey";
        public const string Sort = "Sort";
    }

    public static class TagsJSONPropertyMapper
    {
        public const string TagTextId = "TagTextId";
        public const string TagTypeId = "TagTypeId";
        public const string MappingId = "MappingId";
    }


    public static class ChecklistQuestionJSONPropertyMapper
    {
        public const string Id = "ListQuestionKey";
        public const string QuestionKey = "QuestionKey";
        public const string QuestionType = "QuestionType";
        public const string IsRequired = "RequiredFlag";
        public const string Text = "QuestionText";
        public const string FoodItems = "FoodItems";
        public const string ResponseOptions = "Responses";
        public const string QuestionResponses = "QuestionResponse";
        public const string UserComments = "UserComments";
        public const string HelpText = "QuestionHelpText";
        public const string ImageFileName = "ImageFileName";
        public const string PhotoRequirement = "PhotoRequirement";
        public const string AllowNAFoodItemFlag = "AllowNAFoodItemFlag";
        public const string QuestionTrainingKey = "QuestionTrainingKey";
        public const string QuestionTrainingType = "QuestionTrainingType";
        public const string QuestionTrainingNameText = "QuestionTrainingNameText";
        public const string QuestionTrainingDescriptionText = "QuestionTrainingDescriptionText";
        public const string QuestionTrainingUrls = "QuestionTrainingUrls";
        public const string QuestionSort = "QuestionSort";
        public const string ObservedQuestions = "ObservedQuestions";
        public const string MinimumPreferred = "MinimumPreferred";
        public const string AddResponseInTitle = "AddResponseTextToNameFlag";
        public const string RandomizeFoodItemsFlag = "RandomizeFoodItemsFlag";
        public const string ExcludeBluetoothMetrics = "ExcludeBluetoothMetrics";
        public const string EnableClearQuestionFlag = "EnableClearQuestionFlag";
        public const string EnableLabelPrintFlag = "EnableLabelPrintFlag";
        public const string Products = "Products";
        public const string SKU = "SKU";
        public const string QuantityOnHand = "QuantityOnHand";
        public const string IsChild = "IsChild";
        public const string IsTriggerQuestion = "IsTriggerQuestion";
        public const string TriggerQuestionID = "TriggerQuestionID";
        public const string DateAndTimeFormat = "DateAndTimeFormat";
        public const string ResponseScored = "ResponseScored";
        public const string Tags = "Tags";


    }

    public static class TokenVerificationResponseJSONPropertyMapper
    {
        public const string Active = "active";
        public const string Scope = "scope";
        public const string Username = "username";
        public const string Exp = "exp";
        public const string Iat = "iat";
        public const string Sub = "sub";
        public const string Aud = "aud";
        public const string Iss = "iss";
        public const string Jti = "jti";
        public const string TokenType = "token_type";
        public const string ClientId = "client_id";
        public const string UserId = "uid";
    }

    public static class OktaCodeResponseJSONPropertyMapper
    {
        public const string AccessToken = "access_token";
        public const string TokenType = "token_type";
        public const string ExpiresIn = "expires_in";
        public const string Scope = "scope";
        public const string RefershToken = "refresh_token";
        public const string IdToken = "id_token";
    }

    public static class ChecklistPercentCompleteJSONPropertyMapper
    {
        public const string PercentComplete = "PercentComplete";
        public const string GoalDelta = "GoalDelta";
        public const string Goal = "Goal";
    }

    public static class ChecklistDayTypeJSONPropertyMapper
    {
        public const string Days7 = "7Days";
        public const string Days30 = "30Days";
    }

    public static class QuestionFoodItemJSONPropertyMapper
    {
        public const string Id = "FoodItemKey";
        public const string Text = "FoodItemText";
        public const string TextId = "FoodItemId";
        public const string Type = "FoodItemType";
        public const string BatchWorkflow = "BatchWorkflow";
        public const string ComplianceTemperatureLow = "ComplianceTemperatureLow";
        public const string ComplianceTemperatureHigh = "ComplianceTemperatureHigh";
        public const string PreferredTemperatureLow = "PreferredTemperatureLow";
        public const string PreferredTemperatureHigh = "PreferredTemperatureHigh";
        public const string TriggerQuestionID = "TriggerQuestionID";
    }

    public static class ChecklistQuestionLocationJSONPropertyMapper
    {
        public const string ListQuestionKey = "ListQuestionKey";
        public const string LocationIdentifier = "LocationIdentifier";
        public const string InstanceIdentifier = "InstanceIdentifier";
        public const string LocationActiveFlag = "LocationActiveFlag";
        public const string LocationStartDate = "LocationStartDate";
        public const string LocationEndDate = "LocationEndDate";
    }

    public static class FoodItemBatchActionJSONPropertyMapper
    {
        public const string Id = "BatchActionId";
        public const string Name = "BatchActionName";
        public const string ExpiryInterval = "BatchActionExpiryInterval";
        public const string Sort = "BatchActionSort";
        public const string NextCheckListId = "NextCheckListId";
        public const string BatchActionText = "BatchActionText";
        public const string NextFoodItem = "NextFoodItem";
    }

    public static class BatchActionNextFoodItemJSONPropertyMapper
    {
        public const string Id = "FoodItemKey";
        public const string Text = "FoodItemText";
        public const string Type = "FoodItemType";
        public const string ComplianceTemperatureLow = "ComplianceTemperatureLow";
        public const string ComplianceTemperatureHigh = "ComplianceTemperatureHigh";
        public const string PreferredTemperatureLow = "PreferredTemperatureLow";
        public const string PreferredTemperatureHigh = "PreferredTemperatureHigh";
    }

    public static class ResponseOptionJSONPropertyMapper
    {
        public const string ResponseKey = "ResponseKey";
        public const string Text = "ResponseText";
        public const string Sort = "ResponseSort";
        public const string CorrectiveActions = "correctiveActions";
        public const string ResponseCompliant = "ResponseCompliant";
        public const string ResponseType = "ResponseType";
        public const string PhotoRequirement = "PhotoRequirement";
        public const string RangeLow = "RangeLow";
        public const string RangeHigh = "RangeHigh";
        public const string RecommendedOrder = "RecommendedOrder";
        public const string IsChild = "IsChild";
        public const string ResponseOptionText = "ResponseOptionText";
        public const string TriggerQuestionID = "TriggerQuestionID";
    }

    public static class CorrectiveActionJSONPropertyMapper
    {
        public const string CorrectiveActionKey = "CorrectiveActionKey";
        public const string Text = "CorrectiveActionText";
        public const string Sort = "CorrectiveActionSort";
        public const string CorrectiveActionTrainingKey = "CorrectiveActionTrainingKey";
        public const string CorrectiveActionTrainingTypeKey = "CorrectiveActionTrainingTypeKey";
        public const string CorrectiveActionTrainingType = "CorrectiveActionTrainingType";
        public const string CorrectiveActionTrainingNameText = "CorrectiveActionTrainingNameText";
        public const string CorrectiveActionTrainingDescriptionText = "CorrectiveActionTrainingDescriptionText";
        public const string CorrectiveActionTrainingUrls = "CorrectiveActionTrainingUrls";
        public const string PhotoRequirement = "PhotoRequirement";
        public const string PhotoRequirementId = "PhotoRequirementId";
        public const string Tags = "Tags";
        public const string CorrectiveActionUniqueBaseID = "CorrectiveActionUniqueBaseID";
        public const string ComplianceRangeLow = "ComplianceRangeLow";
        public const string ComplianceRangeHigh = "ComplianceRangeHigh";
        public const string ComplianceAllValuesFlag = "ComplianceAllValuesFlag";
    }

    public static class CITrainingJSONPropertyMapper
    {
        public const string TrainingId = "TrainingId";
        public const string CorrectiveActionId = "CorrectiveActionId";
        public const string TrainingName = "TrainingName";
        public const string TrainingDescription = "TrainingDescription";
        public const string TrainingType = "TrainingType";
        public const string TrainingURL = "TrainingURL";
        public const string TrainingImageURL = "TrainingImageURL";
    }

    public static class CommentResponseJSONPropertyMapper
    {
        public const string CommentTimestamp = "CommentTimestamp";
        public const string CommentUser = "CommentUser";
        public const string CommentText = "CommentText";
        public const string CommentImageName = "ImageFileName";
    }

    public static class QuestionResponseJSONPropertyMapper
    {
        public const string ResponseTimestamp = "QuestionResponseItemTimestamp";
        public const string ResponseUser = "QuestionResponseItemUsername";
        public const string ResponseValue = "QuestionResponseItemValue";
        public const string ResponseValue2 = "QuestionResponseItemValue2";
        public const string ResponseKey = "QuestionResponseItemKey";
        public const string SelectedFoodItem = "QuestionResponseSelectedFoodItem";
        public const string SelectedFoodItemId = "FoodItemKey";
        public const string ComplianceTemperatureLow = "ComplianceTemperatureLow";
        public const string ComplianceTemperatureHigh = "ComplianceTemperatureHigh";
        public const string PreferredTemperatureLow = "PreferredTemperatureLow";
        public const string PreferredTemperatureHigh = "PreferredTemperatureHigh";
        public const string ResponseCompliant = "ResponseCompliant";
        public const string ResponseType = "ResponseType";
        public const string RangeHigh = "RangeHigh";
        public const string RangeLow = "RangeLow";
        public const string SelectedFoodItemBluetoothThermometerUsed = "SelectedFoodItemBluetoothThermometerUsed";
        public const string CorrectiveActionResponse = "QuestionResponseItemCorrectiveActionResponse";
        public const string BatchNumber = "BatchNumber";
        public const string BatchQuantity = "BatchQuantity";
        public const string ComplianceTPMLow = "ComplianceTPMLow";
        public const string ComplianceTPMHigh = "ComplianceTPMHigh";
        public const string PreferredTPMLow = "PreferredTPMLow";
        public const string PreferredTPMHigh = "PreferredTPMHigh";
        public const string IsTriggerType = "IsTriggerType";
    }
    public static class CorrectiveActionResponseJSONPropertyMapper
    {
        public const string CorrectiveActionResponseValues = "QuestionResponseItemCorrectiveActionResponseValue";
        public const string CorrectiveActionResponseTimestamp = "QuestionResponseItemCorrectiveActionResponseTimestamp";
        public const string CorrectiveActionResponseUser = "QuestionResponseItemCorrectiveActionResponseUsername";
        public const string CorrectiveActionImageFileName = "QuestionResponseItemCorrectiveActionImageFileName";
    }

    public static class CriticalItemCorrectiveActionJSONPropertyMapper
    {
        public const string CorrectiveActionId = "CorrectiveActionId";
        public const string SiteIdentifier = "SiteIdentifier";
        public const string CriticalItemDescription = "CriticalItemDescription";
        public const string Title = "CriticalItemTitle";
        public const string CorrectiveActionDescription = "CorrectiveActionDescription";
        public const string CorrectiveActionStatusId = "CorrectiveActionStatusId";
        public const string IssueSource = "IssueSource";
        public const string IssueDateTime = "IssueDate";
        public const string DueDateTime = "DueDate";
        public const string ClosedDateTime = "ClosedDate";
        public const string ClosedBy = "ClosedBy";
        public const string Resolution = "Resolution";
        public const string Comments = "Comments";
        public const string PhotoURL = "PhotoURL";
        public const string CorrectiveActionIdentifier = "CorrectiveActionIdentifier";
        public const string LocationNumber = "LocationNumber";
        public const string LocationName = "LocationName";
    }

    public static class NotificationJSONPropertyMapper
    {
        public const string MessageId = "MessageId";
        public const string MessageIdentifier = "MessageIdentifier";
        public const string MessageTitle = "MessageTitle";
        public const string MessagePriority = "MessagePriority";
        public const string MessageDateUtc = "MessageDateUtc";
        public const string MessageDateTime = "MessageDateTime";
        public const string MessageText = "MessageText";
        public const string RtmDetail = "RtmDetail";
    }

    public static class RtmDetailJSONPropertyMapper
    {
        public const string AlarmDateUtc = "AlarmDateUtc";
    }

    public static class NotificationLocationSelectJSONPropertyMapper
    {
        public const string ServiceLocationKey = "ServiceLocationKey";
        public const string Country = "Country";
        public const string CountryIdentifier = "CountryIdentifier";
        public const string State = "State";
        public const string StateIdentifier = "StateIdentifier";
        public const string City = "City";
    }

    public static class LocalizedAppConstantsLanguageJSONPropertyMapper
    {
        public const string LanguageCode = "LanguageCode";
        public const string AppConstants = "AppConstants";
        public const string UserReportLanguage = "UserReportLanguage";
        public const string LanguageDisplayName = "LanguageDisplayName";
    }
    public static class LocalizedAppConstantJSONPropertyMapper
    {
        public const string TextValueName = "TextKey";
        public const string TextValue = "TextValue";
    }
    public static class ConfiguredLanguageJSONPropertyMapper
    {
        public const string LanguageCode = "LanguageCode";
        public const string LanguageName = "LanguageName";
    }

    public static class DeviceConfigurationJSONPropertyMapper
    {
        public const string DeviceConfiguration = "DeviceConfiguration";
        public const string DeviceId = "DeviceId";
        public const string LocationId = "LocationIdentifier";
        public const string LocationName = "LocationName";
        public const string ConfiguredLanguages = "ConfiguredLanguages";
        public const string CookingLowTemperature = "CookingLowTemperature";
        public const string CookingHighTemperature = "CookingHighTemperature";
        public const string HotHoldingLowTemperature = "HotHoldingLowTemperature";
        public const string HotHoldingHighTemperature = "HotHoldingHighTemperature";
        public const string CoolingLowTemperature = "CoolingLowTemperature";
        public const string CoolingHighTemperature = "CoolingHighTemperature";
        public const string ColdHoldingLowTemperature = "ColdHoldingLowTemperature";
        public const string ColdHoldingHighTemperature = "ColdHoldingHighTemperature";
        public const string AutoRecurringWaitMinutes = "AutoRecurringWaitMinutes";
        public const string SessionDuration = "SessionDuration";
        public const string EnableBluetoothTemperatureDevice = "EnableBluetoothTemperatureDevice";
        public const string EnableCriticalItemDisplay = "EnableCriticalItemDisplay";
        public const string ChecklistLoadThreshold = "ChecklistLoadThreshold";
        public const string TemperatureScaleDisplay = "TemperatureScaleDisplay";
        public const string BluetoothTemperatureAutoLock = "BluetoothTemperatureAutoLock";
        public const string BatchChecklistDuration = "BatchChecklistDuration";
        public const string MeasureButtonStart = "MeasureButtonStart";
        public const string CheckVersion = "CheckVersion";
        public const string HideComplianceMetrics = "HideComplianceMetrics";
        public const string HideChecklistSubmitted = "HideChecklistSubmitted";
        public const string RetainPyrometerConnection = "RetainPyrometerConnection";
        public const string EnableComments = "EnableComments";
        public const string EnableClearChecklist = "EnableClearChecklist";
        public const string EnableResetBYOD = "EnableResetBYOD";
        public const string EnableUserManagement = "EnableUserManagement";
        public const string RegenListWithPreferredRange = "RegenListWithPreferredRange";
        public const string LargeTempTextIsOn = "LargeTempTextIsOn";
        public const string EnableCustomerPortalforReports = "EnableCustomerPortalforReports";
        public const string DefaultPyrometer = "DefaultPyrometer";
        public const string DefaultPyrometerV2 = "DefaultPyrometerV2";
        public const string DefaultPyrometerV3 = "DefaultPyrometerV3";
        public const string EnableCustomerPortalForReports = "EnableCustomerPortalForReports";
        public const string EnableDailyPendingChecklist = "EnableDailyPendingChecklist";
        public const string GreenMinimum = "GreenMinimum";
        public const string GreenMaximum = "GreenMaximum";
        public const string YellowMaximum = "YellowMaximum";
        public const string YellowMinimum = "YellowMinimum";
        public const string RedMaximum = "RedMaximum";
        public const string RedMinimum = "RedMinimum";
        public const string RedColorCode = "RedColorCode";
        public const string YellowColorCode = "YellowColorCode";
        public const string GreenColorCode = "GreenColorCode";
        public const string DefaultLanguage = "DefaultLanguage";
        public const string EnableSendUsMessageCheckbox = "EnableSendUsMessageCheckbox";
        public const string SendUsMessageUrl = "SendUsMessageUrl";
        public const string EnablePhoneNumber = "EnablePhoneNumber";
        public const string PhoneNumberId = "PhoneNumberId";
        public const string PhoneNumber = "PhoneNumber";
        public const string EnableInStoreService = "EnableInStoreService";
        public const string IsClockStatusEnabled = "IsClockStatusEnabled";
        public const string RtmType = "RtmType";
        public const string ChecklistDetailsReport = "ChecklistDetailsReport";
        public const string ProductActivation = "ProductActivation";
        public const string CompanyName = "CompanyName";
        public const string ActivationKey = "ActivationKey";
        public const string EnableRtm = "EnableRtm";
        public const string EnableQualityControlOffline = "EnableQualityControlOffline";
        public const string EnablePushServiceSignal = "EnablePushServiceSignal";
        public const string EnablePendingActions = "EnablePendingActions";
        public const string CustomComplainceIcons = "CustomComplainceIcons";
        public const string EnableListStatusCustomIcon = "EnableListStatusCustomIcon";
        public const string EnableNewUI = "EnableNewUI";
        public const string HistoryChecklistGrouping = "HistoryChecklistGrouping";
        public const string CheckSpeedAsync = "CheckSpeedAsync";
        public const string PingTestlantency = "PingTestlantency";
        public const string EnabledSpeedCheck = "EnabledSpeedCheck";
        public const string DownLoadspedTimeoutlantency = "DownLoadspedTimeoutlantency";
        public const string PerformanceToggleVisibility = "PerformanceToggleVisibility";
        public const string PushNotificationEnabled = "PushNotificationEnabled";
        public const string LogToggleVisibility = "LogToggleVisibility";
        public const string IsPendoEnabled = "EnableLogging";
    }

    public static class HaccpReportJSONMapper
    {
        public const string HaccpYesterdayReport = "YesterdayReport";
        public const string HaccpSevenDayReport = "SevenDayReport";
        public const string HaccpThirtyDayReport = "ThirtyDayReport";
    }

    public static class HaccpTimeReportJSONMapper
    {
        public const string OutOfCompliancePercentages = "OutOfCompliancePercentages";
        public const string ExceptionTypes = "ExceptionTypes";
    }

    public static class HaccpExceptionTypeJSONMapper
    {
        public const string Name = "Name";
        public const string Departments = "Departments";
    }

    public static class HaccpCompliancePercentageJSONMapper
    {
        public const string PercentageType = "PercentageType";
        public const string CompliantChecklistCount = "CompliantChecklistCount";
        public const string TotalCheckListCount = "TotalCheckListCount";
        public const string CompliancePCT = "CompliancePCT";
        public const string ServiceLocationId = "ServiceLocationId";
    }

    public static class HaccpDepartmentJSONMapper
    {
        public const string Name = "Name";
        public const string DepartmentPercentage = "DepartmentPercentage";
        public const string OutOfComplianceDetails = "OutOfComplianceDetails";
    }

    public static class HaccpDepartmentReportJSONMapper
    {
        public const string ChecklistCompletion = "ChecklistCompletion";
        public const string MissedChecklists = "MissedChecklists";
    }

    public static class HaccpReportChecklistJSONMapper
    {
        public const string DepartmentName = "DepartmentName";
        public const string ChecklistText = "ChecklistText";
        public const string ExceptionName = "ExceptionName";
        public const string PositiveResponses = "PositiveResponses";
        public const string ExceptionCount = "ExceptionCount";
        public const string ExceptionPCT = "ExceptionPCT";
    }

    public static class DepartmentJSONPropertyMapper
    {
        public const string ListAreaName = "ListAreaName";
        public const string ListArea = "ListAreaText";
        public const string IconUri = "IconUri";
        public const string AreaIconName = "AreaIconName";
        public const string IconUpdatedDateTime = "IconUpdatedDateTime";
    }

    public static class DepartmentReportListJSONPropertyMapper
    {
        public const string Yesterday = "Yesterday";
        public const string SevenDay = "7Day";
        public const string ThirtyDay = "30Day";
        public const string SixtyDay = "60Day";
    }

    public static class DepartmentReportItemJSONMapper
    {
        public const string Departments = "Departments";
    }

    public static class DepartmentReportDetailJSONMapper
    {
        public const string AreaName = "AreaName";
        public const string ReportAvailability = "ReportAvailability";
    }

    public static class YesterdayReportSummaryJSONPropertyMapper
    {
        public const string CompliantListCount = "CompliantListCount";
        public const string CompliantListTotal = "CompliantListTotal";
        public const string CompliantListPercentage = "CompliantListPercentage";
        public const string CompliantQuestionsCount = "CompliantQuestionsCount";
        public const string CompliantQuestionsTotal = "CompliantQuestionsTotal";
        public const string CompliantQuestionsPercentage = "CompliantQuestionsPercentage";
        public const string CompliantSubmittedLists = "CompliantSubmittedLists";
    }

    public static class YesterdayReportItemJSONPropertyMapper
    {
        public const string ListKey = "ListKey";
        public const string ListName = "ListName";
        public const string ListType = "ListType";
        public const string SubmittedDeviceTime = "SubmittedDeviceTime";
        public const string SubmittedServerTime = "SubmittedServerTime";
        public const string ListExpirationStatus = "ListExpirationStatus";
        public const string QuestionCompliant = "QuestionCompliant";
        public const string FileName = "FileName";
        public const string Questions = "Questions";
    }

    public static class AuthNRequestBodyJSONPropertyMapper
    {
        public const string Username = "username";
        public const string Password = "password";
    }

    public static class AuthNResponseJSONPropertyMapper
    {
        public const string Status = "status";
        public const string SessionToken = "sessionToken";
        public const string Embedded = "_embedded";
    }

    public static class OktaEmbeddedUserJSONPropertyMapper
    {
        public const string User = "user";
    }

    public static class OktaUserJSONPropertyMapper
    {
        public const string Id = "id";
        public const string Status = "status";
        public const string Profile = "profile";
    }

    public static class OktaPermissionJSONPropertyMapper
    {
        public const string PageName = "PageName";
        public const string Access = "Access";
        public const string GroupName = "GroupName";
    }


    public static class OktaProfileJSONPropertyMapper
    {
        public const string FirstName = "firstName";
        public const string LastName = "lastName";
        public const string Login = "login";
        public const string Locale = "locale";
        public const string Title = "title";
        public const string StoreNumber = "storenumber";
        public const string ECAARole = "ECAA_Role";
        public const string ECAACorporateCustomer = "ECAA_CorporateCustomer";
        public const string ECAAServiceLocation = "ECAA_ServiceLocation";
        public const string CountryCode = "countryCode";
        public const string clock_status = "ClockStatus";
    }

    public static class OktaSessionJSONPropertyMapper
    {
        public const string Login = "login";
        public const string SessionExpiration = "expiresAt";
        public const string Status = "status";
        public const string Id = "id";
        public const string IsPasswordChange = "IsPasswordChange";
        public const string IsRoleChange = "IsRoleChange";
        public const string DisableRoles = "DisableRoles";
        public const string IsRemoveLocation = "IsRemoveLocation";
        public const string IsAddLocation = "IsAddLocation";
        public const string RoleKey = "RoleKey";
        public const string RoleName = "RoleName";
        public const string CorporateAccountId = "CorporateAccountId";
        public const string ModifiedRoleName = "modifiedRoleName";
        public const string ModifiedRoleKey = "modifiedRoleKey";


    }

    public static class OktaJWTTokenJSONPropertyMapper
    {
        public const string JWTToken = "jwtToken";
    }

    public static class ServiceLocationJSONPropertyMapper
    {
        public const string LocationIdentifier = "LocationIdentifier";
        public const string CorporateId = "CorporateAccountId";
        public const string LocationName = "LocationName";
        public const string LocationNumber = "LocationNumber";
        public const string StreetAddress1 = "StreetAddress1";
        public const string StreetAddress2 = "StreetAddress2";
        public const string City = "City";
        public const string State = "StateProviceName";
        public const string PostalCode = "PostalCode";
        public const string Longitude = "Longitude";
        public const string Latitude = "Latitude";
        public const string MilesAway = "MilesAway";
    }

    public static class MobileReportJSONPropertyMapper
    {
        #region KPIReportIndicators constants
        public const string GreenKey = "GreenKey";
        public const string GreenImageUri = "GreenImage";
        public const string YellowKey = "YellowKey";
        public const string YellowImageUri = "YellowImage";
        public const string RedKey = "RedKey";
        public const string RedImageUri = "RedImage";
        public const string GrayKey = "GrayKey";
        public const string GrayImageUri = "GrayImage";
        #endregion

        #region ScoreMetadata constants
        public const string MetadataAreaName = "AreaName";
        public const string MetadataServiceLocationIdentifierName = "ServiceLocationIdentifierName";
        public const string MetadataMonth1Name = "Month1Name";
        public const string MetadataMonth2Name = "Month2Name";
        public const string MetadataMonth3Name = "Month3Name";
        #endregion

        #region
        public const string FrsScoreAreaName = "AreaName";
        public const string FrsScoreServiceLocationIdentifier = "ServiceLocationIdentifier";
        public const string FrsScoreMonth1Score = "Month1Score";
        public const string FrsScoreMonth2Score = "Month2Score";
        public const string FrsScoreMonth3Score = "Month3Score";
        #endregion

        public const string ReportIndicators = "ReportColorKey";
        public const string ScoreMetadata = "ScoreMetadata";
        public const string FrsScores = "FrsScores";
    }

    public static class DepartmentTrainingItemJSONPropertyMapper
    {
        public const string TrainingId = "TrainingId";
        public const string TrainingName = "TrainingName";
        public const string TrainingDescription = "TrainingDescription";
        public const string TrainingTypeId = "TrainingTypeId";
        public const string TrainingType = "TrainingType";
        public const string TrainingUrl = "TrainingUrl";
        public const string CorporateAccountId = "CorporateAccountId";
        public const string LanguageId = "LanguageId";
        public const string LanguageCode = "LanguageCode";
        public const string ActiveFlag = "ActiveFlag";
        public const string AreaTextId = "AreaTextId";
        public const string Area = "Area";
        public const string GlobalRegionId = "GlobalRegionId";
    }

    public static class TrainingDepartmentJSONPropertyMapper
    {
        public const string CorporateAccountId = "CorporateAccountId";
        public const string CorporateAccountName = "CorporateAccountName";
        public const string AreaTextId = "AreaTextId";
        public const string AreaName = "AreaName";
        public const string AreaValueName = "AreaValueName";
        public const string LanguageId = "LanguageId";
        public const string LanguageCode = "LanguageCode";
    }

    public static class ServiceRequestJSONPropertyMapper
    {
        public const string IsEmergency = "IsEmergency";
        public const string WaitUntilNextBusinessDay = "WaitUntilNextBusinessDay";
        public const string FirstName = "FirstName";
        public const string LastName = "LastName";
        public const string Phone = "Phone";
        public const string AlternatePhone = "AlternatePhone";
        public const string StoreName = "StoreName";
        public const string Address = "Address";
        public const string City = "City";
        public const string ZIP = "ZIP";
        public const string NatureOfRequest = "NatureOfRequest";
        public const string StoreNumber = "StoreNumber";
        public const string StoreDepartment = "StoreDepartment";
        public const string State = "State";
    }

    public static class KPIScoreDetailsJsonPropertyMapper
    {
        #region MobileAppScoreDetail constants
        public const string ChecklistName = "ChecklistName";
        public const string SubmittedDate = "SubmittedDate";
        public const string ExceptionPercentage = "ExceptionPercentage";
        #endregion

        #region FrsScoreDetail constants
        public const string SurveyName = "SurveyName";
        public const string ServiceDate = "ServiceDate";
        public const string ColorKey = "ColorKey";
        #endregion

        #region RegulatoryScoreDetail constants
        #endregion
    }

    public static class StoreEquipmentInventoryJSONPropertyMapper
    {
        public const string LocationInventory = "LocationInventory";
    }

    public static class EquipmentInventoryJSONPropertyMapper
    {
        public const string EquipmentInventory = "EquipmentInventory";
        public const string LocationAvailabilities = "LocationAvailabilities";
        public const string EquipmentAssignments = "EquipmentAssignments";
        public const string DeviceId = "DeviceId";
    }

    public static class LocationInventoryJSONPropertyMapper
    {
        public const string SelectionValues = "SelectionValues";
        public const string LocationAvailabilities = "LocationAvailabilities";
        public const string LocationEquipment = "LocationEquipment";
    }

    public static class SelectionValuesJSONPropertyMapper
    {
        public const string ListTypes = "ListTypes";
        public const string WeekDays = "WeekDays";
        public const string LocationAvailabilties = "Availabilities";
        public const string LocationEquipment = "Equipment";
        public const string LocationEquipmentComponents = "LocationEquipmentComponents";
        public const string FoodItems = "FoodItems";
    }

    public static class LocationInventoryValuesJSONPropertyMapper
    {
        public const string ValueId = "ValueId";
        public const string ValueText = "ValueText";
    }

    public static class LocationEquipmentInventoryValuesJSONPropertyMapper
    {
        public const string EquipmentKey = "EquipmentKey";
        public const string EquipmentNameKey = "EquipmentNameKey";
        public const string EquipmentName = "EquipmentName";
        public const string HasComponentFlag = "HasComponentFlag";
        public const string ActiveFlag = "ActiveFlag";
        public const string ComponentCount = "ComponentCount";
        public const string ComponentName = "ComponentName";
        public const string ComponentNameKey = "ComponentNameKey";
        public const string EquipmentFoodItems = "EquipmentFoodItems";
    }

    public static class LocationAvailabilitiesJSONPropertyMapper
    {
        public const string AvailabilityIdentifier = "AvailabilityIdentifier";
        public const string LocationId = "LocationId";
        public const string AvailabilityNameKey = "AvailabilityNameKey";
        public const string LocationName = "LocationName";
        public const string LocationIdentifier = "LocationIdentifier";
        public const string AvailabilityName = "AvailabilityName";
        public const string StartTime = "StartTime";
        public const string EndTime = "EndTime";
        public const string AvailabilityDays = "AvailabilityDays";
    }

    public static class AvailabilityDaysJSONPropertyMapper
    {
        public const string AvailabilityIdentifier = "AvailabilityIdentifier";
        public const string DayId = "DayId";
        public const string DayName = "DayName";
    }

    public static class LocationEquipmentJSONPropertyMapper
    {
        public const string EquipmentKey = "EquipmentKey";
        public const string EquipmentLocationIdentifier = "EquipmentLocationIdentifier";
        public const string EquipmentNameKey = "EquipmentNameKey";
        public const string EquipmentName = "EquipmentName";
        public const string HasComponentFlag = "HasComponentFlag";
        public const string ComponentNameKey = "ComponentNameKey";
        public const string ComponentName = "ComponentName";
        public const string ComponentCount = "ComponentCount";
        public const string EquipmentAssignment = "EquipmentAssignment";
    }

    public static class EquipmentAssignmentJSONPropertyMapper
    {
        public const string EquipmentKey = "EquipmentKey";
        public const string EquipmentLocationIdentifier = "EquipmentLocationIdentifier";
        public const string EquipmentNameKey = "EquipmentNameKey";
        public const string EquipmentName = "EquipmentName";
        public const string EquipmentAssignmentIdentifier = "EquipmentAssignmentIdentifier";
        public const string LocationIdentifier = "LocationIdentifier";
        public const string ComponentNameKey = "ComponentNameKey";
        public const string ComponentName = "ComponentName";
        public const string ComponentNumber = "ComponentNumber";
        public const string AvailabilityIdentifier = "AvailabilityIdentifier";
        public const string AvailabilityName = "AvailabilityName";
        public const string ChecklistTypeKey = "ChecklistTypeKey";
        public const string ChecklistTypeName = "ChecklistTypeName";
        public const string EquipmentAssignmentFoodItems = "EquipmentAssignmentFoodItems";
    }

    public static class EquipmentAssignmentFoodItemsJSONPropertyMapper
    {
        public const string EquipmentFoodItemKey = "EquipmentFoodItemKey";
        public const string EquipmentAssignmentIdentifier = "EquipmentAssignmentIdentifier";
        public const string FoodItemKey = "FoodItemDetailKey";
        public const string FoodItemName = "FoodItemName";
    }

    public static class CustomPayloadJSONPropertyMapperNameConstants
    {
        public const string MessageId = "MessageId";
        public const string MessageIdentifier = "MessageIdentifier";
        public const string MessageDateTime = "MessageDateTime";
        public const string MessageTitle = "MessageTitle";
        public const string MessagePriority = "MessagePriority";
        public const string MessageText = "MessageText";
    }
    public static class WalmartClockStatusQueryMapper
    {
        public const string Query = "query";
    }
    public static class WalmartAssociateMapper
    {
        public const string UserId = "userId";
        public const string FirstName = "firstName";
        public const string LastName = "lastName";
        public const string Punch = "punch";
    }

    public static class WalmartAssociatePunchMapper
    {
        public const string ClockStatus = "clockStatus";
        public const string ClockStatusDesc = "clockStatusDesc";
        public const string UserId = "userId";
        public const string LastPunchType = "lastPunchType";
        public const string GetAssociateById = "getAssociateById";
        public const string Data = "data";
        public const string AccessToken = "access_token";
        public const string TokenType = "token_type";
        public const string ExpiresIn = "expires_in";
    }

    public static class ProductJSONPropertyMapper
    {
        public const string ProductKey = "ProductKey";
        public const string ProductSort = "ProductSort";
        public const string ProductType = "ProductType";
        public const string ListQuestionKey = "ListQuestionKey";
        public const string ProductTextId = "ProductTextId";
        public const string SKUTextName = "SKUTextName";
        public const string UnitofMeasureText = "UnitofMeasureText";
        public const string RecommendedOnHandText = "RecommendedOnHandText";
        public const string IsCritical = "IsCritical";
        public const string DateTime = "DateTime";
        public const string QuantityOnHandText = "QuantityOnHandText";
        public const string RecommendedOrder = "RecommendedOrder";
    }

    public static class ChecklistAreaNameMapper
    {
        public const string AreaTextId = "AreaTextId";
        public const string AreaName = "AreaName";
    }

    public static class ChecklistNameMapper
    {
        public const string ListId = "ListId";
        public const string AreaTextId = "AreaTextId";
        public const string ListName = "ListName";
    }

    public static class B2CUserDetailsMappers
    {
        public const string Userkey = "UserKey";
        public const string Userid = "UserID";
        public const string FirstName = "FirstName";
        public const string LastName = "LastName";
        public const string Role = "Role";
        public const string LocationIdentifier = "LocationIdentifier";
        public const string IsTemp = "IsTemp";
    }

    public static class B2CUpdateAPIResponseMappers
    {
        public const string CodeId = "CodeId";
        public const string StatusCode = "statusCode";
        public const string Content = "content";
       
    }

    public static class ScoredChecklistDetailsMappers
    {
        public const string ListExpiration = "ListExpiration";
    }

    public static class FilterAreasModelMappers
    {
        public const string UserName = "UserName";
        public const string ListAreaTextIds = "ListAreaTextIds";

    }


}
