using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Newtonsoft.Json;
using ScrollBehaviourSample;
using ScrollBehaviourSample.Common;
using ScrollBehaviourSample.Models;

public class NewBaseType :BindableBase
{ 
    private ObservableCollection<ChecklistQuestion> _items;
    public ObservableCollection<ChecklistQuestion> Items
    {
        get { return _items; }
        set { SetProperty(ref _items, value); }
    } 
}

public class MainViewModel : NewBaseType
{
    public ICommand LoadDataCommand { get; set; }
    public MainViewModel()
    {
        LoadDataCommand = new Command(() => LoadDataCommandExecute());

    }

    private void LoadDataCommandExecute()
    {
        if (Items == null || Items.Count == 0)
        {
            Items = new ObservableCollection<ChecklistQuestion>(GetData());
        }
    }

    private static List<ChecklistQuestion> GetData()
    {
        List<ChecklistQuestion> checklistQuestions = new List<ChecklistQuestion>();
        var assembly = typeof(App).GetTypeInfo().Assembly;
        if (assembly != null)
        {

            var resourceStream = assembly.GetManifestResourceStream(Constants.SAMPLE_DATA_FILE);
            if (resourceStream != null)
            {
                using (System.IO.Stream stream = resourceStream)
                {
                    using (System.IO.StreamReader r = new System.IO.StreamReader(stream))
                    {
                        var fileContent = r.ReadToEnd();
                        var deserialized = JsonConvert.DeserializeObject<List<ChecklistQuestion>>(fileContent);
                        if (deserialized != null)
                        {
                            checklistQuestions = deserialized;
                        }
                    }
                }
            }

        }
        return checklistQuestions;
    }
}
