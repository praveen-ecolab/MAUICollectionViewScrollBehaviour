using System;

namespace ScrollBehaviourSample.Common
{
    public enum ExpirationStatus
    {
        Expired = 1,
        NotExpired = 2
    }

    public enum SubmissionStatus
    {
        Submitted = 1,
        AutoSubmitted = 2,
        ManualSubmissionInitiated = 3,
		AlwaysOnDevice = 4,
		CreatedExpiredInstance = 5,
        SubmissionFailed = 6,
        NotSubmitted = 7
    }

    public enum ChecklistState
    {
        Completed = 1,
        NotCompleted = 2,
        PartiallyCompleted= 3

    }

    public enum ComplianceStatus
	{
		Compliant = 1,
		NotCompliant = 2
	}

    public enum ChecklistCategory
    {
        Active = 1,
        Upcoming = 2,
        History = 3
    }

    public enum FoodItemType
    {
        Cold = 1,
        Cooling = 2,
        Hot = 3,
        Cooking = 4
    }

    public enum NotificationPriority
    {
        Low = 1,
        Normal = 2,
        High = 3
    }

    public enum NotificationAction
    {
        Read = 1,
        Delete = 2
    }

    public enum AppTargetPlatform
    {
        None = 0,
        iOS = 1,
        Android = 2,
    }
    public enum AppTargetIdiom
    {
        Tablet = 1,
        Phone = 2,
    }

    public enum ChecklistRecurrenceType
    {
        Regular = 0,
        AutoRecurringMaster = 1,
        AutoRecurringInstance = 2,
        ScheduledRecurringMaster = 3,
        ScheduledRecurringInstance = 4,
        CompliantAutoRecurringMaster = 5,
        CompliantAutoRecurringInstance = 6,
        MinimalRequiredRecurringMaster = 7,
        MinimalRequiredRecurringInstance = 8,
        Adhoc = 9
    }

    public enum ScheduleRecurrenceTypeEnum
    {
        NORECURRENCE = 0,
        HOURLY = 1,
        DAILY = 2,
        WEEKLY = 3,
        MONTHLY = 4,
        AUTORECURRING = 5,
        SCHEDULEDRECURRING = 6,
        COMPLIANTAUTORECURRING = 7,
        MINIMUMREQUIREDRECURRING = 8,
        ADHOC = 9,
        REVIEWANDSIGNOFF = 10
    }

    public enum PhotoRequirement
    {
        None = 1,
        Optional = 2,
        Required = 3
    }

    public enum SelectionStateTypes
    {
        None = 1,
        IsDefaultToSelected = 2,
        IsRequireSelected = 3,
        IsAppendWithTemperatureDifferential = 4
    }

    public enum ManagerAccordionType
    {
        CriticalItem,
        Checklist
    }

    public enum AuthenticationStatus
    {
        Success = 0,
        Unauthorized = 1, //incorrect credentials or expired password
        Timeout = 2, //network or gateway timeouts
        Error = 3,
        Processing = 4, //transaction occurring
        SetupRequired = 5,
        forceupdrage =6
    }

    public enum UserStatus
    {
        ACTIVE = 0,
        STAGED = 1,
        DEPROVISIONED = 2,
        PROVISIONED = 3
    }

    public enum ComplianceEnum
    {
        NotAnswered = 0,
        InCompliance = 1,
        OutOfCompliance = 2,
        NonCompliant = 26,
        InComplianceInPreferedRange = 5,
        OutOfComplianceLow = 10,
        OutOfComplianceHigh = 18,
        InComplianceOutOfPreferedLow = 32,
        InComplianceOutOfPreferedHigh = 64,
        InComplianceOutOfPreferedRange = 96
    }

    public enum StorageKeyType
    {
        PrimaryKey,
        ForeignKey
    }

    public enum MorepageEvents
    {
        Notification,
        UserManagement,
        Settings,
        About,    
        ContactUs,
        Logout,
        EnterpriseCorrectiveAction,
        Refresh
    }

    public enum SyncRequired
    {
        NA = 0,
        Yes,
        No
    }

    public enum DownloadReportButtonStates
    {
        Downloading = 0,
        Enabled,
        Disabled
    }
    public enum IdTypeEnum
    {
        WIN=0,
        USERID
        
    }

    public enum ReportDownloadLanguage
    {
        Others=0,
        English
        

    }

    public enum RtmAlarmType
    {
        Threshold = 1,
        LowBattery = 2,
        Inactivity = 4,
        Error = 8,
        DoorContact=16
    }

    public enum SensorType
    {
        Air = 1,
        ProductSimulation = 2,
        DoorContact=3
    }

    public enum PyrometerReadingConverterCode
    {
        BLUE2 = 1,
        MFT,
        EMERSON_OIL,
        THERMOWORKS,
        TESTO,
        TESTO_OIL,
        EBRO_PYRO,
        EBRO_OIL,
        TMD,
        CUSTOM
    }

    public enum TPMConsideration
    {
        TemperatureOnly = 1,
        TemperatureAndTPM,
        TPMOnly
    }

    public enum HomeNavigation
    {
        Checklists,
        PrepnPrint, 
        LobsterInk,
        CorrectiveAction,
        FoodServiceIntel,
        TaskManagement
    }

    public enum TagTypes
    {
        Checklist = 1,
        Question = 2,
        CorrectiveAction = 3

    }


    public enum SyncStatus
    {
        SyncInProgress = 1,
        SyncFailed = 2,
        SyncCompleted = 3,
        CloseBanners = 4,
        Offline = 5,
    }

}
