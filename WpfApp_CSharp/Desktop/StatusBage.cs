using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp_CSharp.Desktop
{
    public partial class StatusBage:UserControl
    {
        // 1. Register the DependencyProperty
        public static readonly DependencyProperty StatusTextProperty =
            DependencyProperty.Register(
                nameof(StatusText), //1. Prperty name
                typeof(string),     //2. propety type
                typeof(StatusBage), //3. Owner type (must match your class name!)
                new PropertyMetadata("Ready")); //4 Default value metadata

        // 2. Standard CLR wrapper property for XAML & C# access
        public string StatusText
        {
            get => (string)GetValue(StatusTextProperty);
            set => SetValue(StatusTextProperty, value);
        }

    }
}
