using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace dz.Converters
{
    public class PlaceholderVisibilityConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            string? text = values[0] as string;
            bool isKeyboardFocused = values[1] is bool kf && kf;
            bool isMouseOver = values[2] is bool mo && mo;
            var thisTextBox = values[3] as DependencyObject;
            var focused = Keyboard.FocusedElement;

            bool hasText = !string.IsNullOrWhiteSpace(text);
            bool isThisFocused = focused == thisTextBox;

            bool isHoveringAlone = isMouseOver && !(focused is TextBox other && other != thisTextBox);

            bool shouldShowPlaceholder =
                !hasText &&
                !isThisFocused &&
                !isKeyboardFocused &&
                !isHoveringAlone;

            return shouldShowPlaceholder ? Visibility.Visible : Visibility.Collapsed;
        }



        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotImplementedException();

    }
}

