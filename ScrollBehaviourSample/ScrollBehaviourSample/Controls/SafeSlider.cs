using System;

namespace ScrollBehaviourSample.Controls;

 public class SafeSlider : Slider
    {
        public static readonly BindableProperty MinProperty =
            BindableProperty.Create(nameof(Min), typeof(double), typeof(SafeSlider), 0D, BindingMode.TwoWay,
                null, propertyChanged: OnMinimumChanged);

        public static readonly BindableProperty MaxProperty =
            BindableProperty.Create(nameof(Max), typeof(double), typeof(SafeSlider), 1D, BindingMode.TwoWay,
                null, OnMaximumChanged);

        public double Min
        {
            get { return Minimum; }
            set { SetValue(MinProperty, value); }
        }

        public double Max
        {
            get { return Maximum; }
            set { SetValue(MinProperty, value); }
        }

        private static void OnMinimumChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var slider = bindable as SafeSlider;
            var minimum = (double)newValue;

            if (minimum >= slider.Maximum)
            {
                slider.Maximum = minimum + 1;
            }

            slider.Minimum = minimum;
        }

        private static void OnMaximumChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var slider = bindable as SafeSlider;
            var maximum = (double)newValue;

            if (maximum <= slider.Minimum)
            {
                slider.Minimum = maximum - 1;
            }

            slider.Maximum = maximum;
        }
    }
