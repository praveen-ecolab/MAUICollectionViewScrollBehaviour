using System.Windows.Input;

namespace ScrollBehaviourSample.Controls;

public partial class ShadowButton : ContentView
{
    public string ButtonText
    {
        get { return (string)GetValue(ButtonTextProperty); }
        set { SetValue(ButtonTextProperty, value); }
    }

    public static readonly BindableProperty ButtonTextProperty =
       BindableProperty.Create("ButtonText", typeof(string), typeof(ShadowButton), string.Empty, BindingMode.OneWay);

    public Style ButtonStyle
    {
        get { return (Style)GetValue(ButtonStyleProperty); }
        set { SetValue(ButtonStyleProperty, value); }
    }

    public static readonly BindableProperty ButtonStyleProperty =
       BindableProperty.Create("ButtonStyle", typeof(Style), typeof(ShadowButton), null, BindingMode.OneWay);

    public ICommand ButtonCommand
    {
        get { return (ICommand)GetValue(ButtonCommandProperty); }
        set { SetValue(ButtonCommandProperty, value); }
    }

    public static readonly BindableProperty ButtonCommandProperty =
       BindableProperty.Create("ButtonCommand", typeof(ICommand), typeof(ShadowButton), null, BindingMode.OneWay);

    public object ButtonCommandParameter
    {
        get { return (object)GetValue(ButtonCommandParameterProperty); }
        set { SetValue(ButtonCommandParameterProperty, value); }
    }

    public static readonly BindableProperty ButtonCommandParameterProperty =
       BindableProperty.Create("ButtonCommandParameter", typeof(object), typeof(ShadowButton), null, BindingMode.OneWay);

    public bool ButtonInputTransparent
    {
        get { return (bool)GetValue(ButtonInputTransparentProperty); }
        set { SetValue(ButtonInputTransparentProperty, value); }
    }

    public static readonly BindableProperty ButtonInputTransparentProperty =
       BindableProperty.Create("ButtonInputTransparent", typeof(bool), typeof(ShadowButton), false, BindingMode.OneWay);

    public bool ButtonIsEnabled
    {
        get { return (bool)GetValue(ButtonIsEnabledProperty); }
        set { SetValue(ButtonIsEnabledProperty, value); }
    }

    public static readonly BindableProperty ButtonIsEnabledProperty =
       BindableProperty.Create("ButtonIsEnabled", typeof(bool), typeof(ShadowButton), true, BindingMode.OneWay);


    public ShadowButton()
    {
        InitializeComponent();
    }
}