using System.Collections.ObjectModel;
using ScrollBehaviourSample.Common;
using ScrollBehaviourSample.Models;

namespace ScrollBehaviourSample;

public class CustomDataTemplateSelector : DataTemplateSelector
{
    public DataTemplate YesNoTemplate { get; set; }
    public DataTemplate TemperatureTemplate { get; set; }
    public DataTemplate ChoiceTemplate { get; set; }
    public DataTemplate UndefinedTemplate { get; set; }
    public DataTemplate ChoiceYesNoTemplate { get; set; }
    public DataTemplate QRCodeScanTemplate { get; set; }
    public DataTemplate BatchTrackingTemplate { get; set; }
    public DataTemplate TextEntryTemplate { get; set; }
    public DataTemplate NumericalRangeTemplate { get; set; }
    public DataTemplate InventoryTemplate { get; set; }
    public DataTemplate OilMonitoringTemplate { get; set; }
    public DataTemplate DateAndTimeTemplate { get; set; }

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
    {
        ChecklistQuestion question = (ChecklistQuestion)item;
        DataTemplate templateToReturn;
        switch (question.QuestionType)
        {
            case ChecklistQuestionType.YesNo:
            case ChecklistQuestionType.AutoResponseComplianceYesNo:
            case ChecklistQuestionType.AutoResponsePreferredYesNo:
                templateToReturn = YesNoTemplate;
                break;
            case ChecklistQuestionType.Temperature:
            case ChecklistQuestionType.AutoAdvanceTemperature:
                templateToReturn = TemperatureTemplate;
                break;
            case ChecklistQuestionType.Choice:
                templateToReturn = ChoiceTemplate;
                break;
            case ChecklistQuestionType.ChoiceYesNo:
                templateToReturn = ChoiceYesNoTemplate;
                break;
            case ChecklistQuestionType.TextEntry:
                templateToReturn = TextEntryTemplate;
                break;
            case ChecklistQuestionType.QRCode:
                templateToReturn = QRCodeScanTemplate;
                break;
            case ChecklistQuestionType.NumericalRange:
                templateToReturn = NumericalRangeTemplate;
                break;
            case ChecklistQuestionType.ChemicalInventory:
                templateToReturn = InventoryTemplate;
                break;
            case ChecklistQuestionType.OilMonitoring:
                templateToReturn = OilMonitoringTemplate;
                break;
            case ChecklistQuestionType.DateAndTime:
                templateToReturn = DateAndTimeTemplate;
                break;
            default:
                templateToReturn = UndefinedTemplate;
                break;
        }
        return templateToReturn;

    }

}
 
