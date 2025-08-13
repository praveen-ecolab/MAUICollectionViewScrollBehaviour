
// using System.Collections.Generic;

using ScrollBehaviourSample.Common.Localization;

namespace ScrollBehaviourSample.Common
{
        public static class Constants
        {
                private static TranslateExtension _translateExtension;
                public static TranslateExtension Translate
                {
                        get
                        {
                                return _translateExtension == null ? new TranslateExtension() : _translateExtension;
                        }
                        set
                        {
                                _translateExtension = value;
                        }
                }

                public static string SelectedCulture
                {
                        get;
                        set;

                }

                public static string SAMPLE_DATA_FILE = "ScrollBehaviourSample.Data.SampleData.json";


                public const int FOODITEM_NO_PRODUCT_AVAILABLE = -200;



                public const int BUTTON_TEXT_LENGTH_RESTRICT_COUNT = 30;


                public const string DEFAULT_APP_CONSTANT_LANGUAGE = "en-US";

                public const string UpdatedResourceId = "ScrollBehaviourSample.Common.Resources.UpdatedAppResources";


                public const decimal numericRangeLow = -99999999999999.98m;
                public const decimal numericRangeHigh = 99999999999999.98m;

        }

}
