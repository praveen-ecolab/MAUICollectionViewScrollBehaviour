using System;
using System.Globalization;
using System.Reflection;
using System.Resources; 
using System.Collections;
using System.ComponentModel;
using static System.Net.Mime.MediaTypeNames;

namespace ScrollBehaviourSample.Common.Localization
{
    [AcceptEmptyServiceProvider]
    [ContentProperty("Text")]
    public class TranslateExtension : IMarkupExtension<BindingBase>
    {
        readonly CultureInfo ci = null;
        const string ResourceId = "ScrollBehaviourSample.Common.Resources.AppResources";
        string UpdatedResourceFilePath = string.Empty;
        public Dictionary<string, string> resourceEntries = new Dictionary<string, string>();

        public static readonly Lazy<ResourceManager> ResMgr = new Lazy<ResourceManager>(
            () => new ResourceManager(ResourceId, IntrospectionExtensions.GetTypeInfo(typeof(TranslateExtension)).Assembly));

        public string Text { get; set; }
        public TranslateExtension()
        {
            try
            {
                if (Constants.SelectedCulture.ToLower() == "nan")
                    Constants.SelectedCulture = Constants.DEFAULT_APP_CONSTANT_LANGUAGE;
                ci = new CultureInfo(!string.IsNullOrEmpty(Constants.SelectedCulture) ? Constants.SelectedCulture : Constants.DEFAULT_APP_CONSTANT_LANGUAGE);
                if (DeviceInfo.Current.Platform == DevicePlatform.Android)
                {
                    UpdatedResourceFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), string.Format("{0}.{1}.resx",
                        Constants.UpdatedResourceId, ci.Name));
                }
                else
                {
                    UpdatedResourceFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "..", "Library", string.Format("{0}.{1}.resx",
                        Constants.UpdatedResourceId, ci.Name));
                }
                if (File.Exists(UpdatedResourceFilePath))
                { 
                    using (FileStream fileStream = new FileStream(UpdatedResourceFilePath, FileMode.Open, FileAccess.Read))
                    {
                        using (ResourceReader reader = new ResourceReader(fileStream))
                        {
                            resourceEntries.Clear();
                            foreach (DictionaryEntry entry in reader)
                            {
                                resourceEntries[entry.Key.ToString()] = entry.Value?.ToString() ?? "";
                            }
                        }
                    } 
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(this.GetType().FullName);

            }
     

        }

        public object ProvideValue(IServiceProvider serviceProvider)
        {
            try
            {
                if (Text == null)
                {
                    return string.Empty;
                }
                if (resourceEntries != null && resourceEntries?.Count > 0 && resourceEntries.ContainsKey(Text))
                {
                    return resourceEntries[Text];
                }
                var translation = ResMgr?.Value.GetString(Text, ci);
                if (translation == null)
                {
                    throw new ArgumentException(
                        string.Format("Key '{0}' was not found in resources '{1}' for culture '{2}'.", Text, ResourceId, ci.Name),
                        "Text");
                }
                return translation;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(this.GetType().FullName);
            }
            return null;
        }

        BindingBase IMarkupExtension<BindingBase>.ProvideValue(IServiceProvider serviceProvider)
        {
            try
            {
                var binding = new Binding
                {
                    Mode = BindingMode.OneWay,
                    Path = $"[{Text}]",
                    Source = Translator.Instance,
                };
                return binding;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(this.GetType().FullName, $"Key- {Text}");
            }
            return null;
        }

        /// <summary>
        /// Returns translated value for the input key
        /// </summary>
        /// <param name="Key"></param>
        /// <returns></returns>
        public string GetValue(string Key)
        {
            try
            {

                if (!string.IsNullOrEmpty(Key))
                {
                    this.Text = Key;
                    return (this.ProvideValue(null) ?? string.Empty).ToString();
                }
                else
                {
                    return string.Empty;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(this.GetType().FullName,$"Key- {Key}");
            }
            return string.Empty;
        }

        
    }

    public class Translator : INotifyPropertyChanged
    {
        const string ResourceId = "ScrollBehaviourSample.Common.Resources.AppResources"; 

        private Dictionary<string, string> _translations;
        public Dictionary<string, string> Translations
        {
            get
            {
                if(_translations == null && Constants.Translate != null)
                {
                    _translations = Constants.Translate.resourceEntries;
                }
                return _translations;
            } 
        }

        public string this[string text]
        {
            get
            {
                try
                {
                    if (text == null)
                    {
                        return string.Empty;
                    }
                    if (Translations != null && Translations?.Count > 0 && Translations.ContainsKey(text))
                    {
                        return Translations[text];
                    }
                    var ci = new CultureInfo(!string.IsNullOrEmpty(Constants.SelectedCulture) ? Constants.SelectedCulture : Constants.DEFAULT_APP_CONSTANT_LANGUAGE);
                    var translation = TranslateExtension.ResMgr?.Value.GetString(text, ci);
                    if (translation == null)
                    {
                        throw new ArgumentException(
                            string.Format("Key '{0}' was not found in resources '{1}' for culture '{2}'.", text, ResourceId, ci.Name),
                            "Text");
                    }
                    return translation;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(this.GetType().FullName, $"Key- {text}");
                }
                return string.Empty;
            }
        }

        public CultureInfo CultureInfo { get; set; }

        public static Translator Instance { get; } = new Translator();

        public event PropertyChangedEventHandler PropertyChanged;

        public void Invalidate()
        {
            _translations = null;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
        }
    }
}
