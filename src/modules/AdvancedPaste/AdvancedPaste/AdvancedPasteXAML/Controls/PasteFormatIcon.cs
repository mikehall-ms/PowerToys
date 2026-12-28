// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;

namespace AdvancedPaste.Controls;

/// <summary>
/// Shows a paste format icon as a filled path when path data is available, otherwise as a Segoe Fluent glyph.
/// </summary>
public sealed partial class PasteFormatIcon : ContentControl
{
    private const double IconSize = 16;

    public static readonly DependencyProperty GlyphProperty =
        DependencyProperty.Register(nameof(Glyph), typeof(string), typeof(PasteFormatIcon), new PropertyMetadata(null, OnIconChanged));

    public static readonly DependencyProperty PathDataProperty =
        DependencyProperty.Register(nameof(PathData), typeof(string), typeof(PasteFormatIcon), new PropertyMetadata(null, OnIconChanged));

    public PasteFormatIcon()
    {
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Center;
        VerticalContentAlignment = VerticalAlignment.Center;
    }

    public string Glyph
    {
        get => (string)GetValue(GlyphProperty);
        set => SetValue(GlyphProperty, value);
    }

    public string PathData
    {
        get => (string)GetValue(PathDataProperty);
        set => SetValue(PathDataProperty, value);
    }

    private static void OnIconChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) => ((PasteFormatIcon)d).UpdateIcon();

    private void UpdateIcon()
    {
        // Each icon needs its own Geometry instance; WinUI does not allow one to be shared between elements.
        Content = string.IsNullOrEmpty(PathData)
            ? new FontIcon { Glyph = Glyph ?? string.Empty, FontSize = IconSize }
            : new PathIcon
            {
                Data = (Geometry)XamlBindingHelper.ConvertValue(typeof(Geometry), PathData),
                Width = IconSize,
                Height = IconSize,
            };
    }
}
