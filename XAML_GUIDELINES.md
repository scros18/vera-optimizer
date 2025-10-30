# XAML Development Guidelines & Validation Thinksheet

## Military/Government-Grade Quality Standards

This document ensures zero XAML parsing errors, maximum maintainability, and professional-grade UI development for Vera Optimizer.

---

## 🎯 Core Principles

1. **Zero Tolerance for Parsing Errors** - All XAML must validate before commit
2. **Sharp, Modern Typography** - Display mode text rendering, no blur
3. **Clean Minimalist Design** - Functional elegance over decoration
4. **Windows 10/11 Compatibility** - Test on both platforms
5. **Accessibility First** - Keyboard navigation, screen reader support

---

## ✅ XAML Validation Checklist

### Before Creating Any XAML File

- [ ] Use proper XML declaration if standalone: `<?xml version="1.0" encoding="utf-8"?>`
- [ ] Include required namespaces:
  - `xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"`
  - `xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"`
- [ ] For UserControls: Add `x:Class="Namespace.ClassName"`
- [ ] For Windows: Add `x:Class="Namespace.WindowName"`

### XML Entity Encoding (Critical!)

**ALWAYS escape these characters in XAML text content:**

| Character | Escape As | Example |
|-----------|-----------|---------|
| `&` | `&amp;` | `Privacy &amp; Security` |
| `<` | `&lt;` | `Value &lt; 10` |
| `>` | `&gt;` | `Value &gt; 5` |
| `"` | `&quot;` | Only in attributes: `Title="&quot;Quote&quot;"` |
| `'` | `&apos;` | Only in attributes with single quotes |

**Special case for newlines:**
- Use `&#10;` for line breaks in XAML text
- Example: `Text="Line 1&#10;Line 2"`

### Comments

✅ **CORRECT:**
```xml
<!-- This is a valid comment -->
<!-- Multi-line comments
     work like this -->
```

❌ **INCORRECT:**
```xml
<!-- Unclosed comment
<!-- Nested <!-- comments --> -->
<!-- Double dash -- inside comment -->
```

### Event Handlers

✅ **CORRECT:**
```xml
<Button Click="OnButtonClick"/>
<Button Click="MyClass.OnButtonClick"/> <!-- Static method -->
```

❌ **INCORRECT:**
```xml
<Button Click="OnButtonClick(sender, e)"/> <!-- Don't include parameters -->
<UserControl x:Name="MyControl">
    <Button Click="OnClick"/> <!-- Need x:Class if using events -->
</UserControl>
```

### Resource References

✅ **CORRECT:**
```xml
<Border Style="{StaticResource GlassCardStyle}"/>
<SolidColorBrush Color="{DynamicResource AccentColor}"/>
```

❌ **INCORRECT:**
```xml
<Border Style="GlassCardStyle"/> <!-- Missing {StaticResource} -->
<Border Style="{StaticResource UnknownStyle}"/> <!-- Must be defined -->
```

---

## 🎨 Typography Standards

### Sharp Text Rendering (Military Grade)

**ALWAYS use these settings on TextBlock elements:**

```xml
<TextBlock Text="Sharp Text" 
           TextOptions.TextFormattingMode="Display"
           TextOptions.TextRenderingMode="ClearType"
           RenderOptions.ClearTypeHint="Enabled"/>
```

### Font Hierarchy

```xml
<!-- H1 - Main Headers -->
<TextBlock FontSize="28" FontWeight="Bold"/>

<!-- H2 - Section Headers -->
<TextBlock FontSize="20" FontWeight="SemiBold"/>

<!-- H3 - Subsection Headers -->
<TextBlock FontSize="16" FontWeight="SemiBold"/>

<!-- Body Text -->
<TextBlock FontSize="13" FontWeight="Normal"/>

<!-- Secondary/Hint Text -->
<TextBlock FontSize="11" FontWeight="Normal" Foreground="#888888"/>

<!-- Small Text/Captions -->
<TextBlock FontSize="10" FontWeight="Normal"/>
```

### Font Family Stack

```xml
FontFamily="Segoe UI, Inter, Roboto, Arial, sans-serif"
```

---

## 🎯 Clean Minimalist Design Patterns

### Border Usage

**Avoid heavy borders. Use subtle shadows and backgrounds instead.**

✅ **CORRECT (Modern):**
```xml
<Border Background="#10FFFFFF" CornerRadius="12">
    <Border.Effect>
        <DropShadowEffect Color="Black" BlurRadius="20" 
                          Opacity="0.1" ShadowDepth="2"/>
    </Border.Effect>
</Border>
```

❌ **INCORRECT (Outdated):**
```xml
<Border BorderBrush="Black" BorderThickness="2">
    <!-- Harsh, outdated look -->
</Border>
```

### Spacing & Padding

- **Container Margin:** 20px
- **Card Padding:** 20px
- **Element Spacing:** 8-12px
- **Section Spacing:** 30px

### Color Palette (Vera Optimizer)

```xml
<!-- Primary Colors -->
#FF6B3D  - Vera Orange (Primary Accent)
#00FFF0  - Cyan Highlight
#4FACFE  - Blue Info

<!-- Status Colors -->
#27C93F  - Success Green
#FFD600  - Warning Yellow
#FF5F56  - Error Red

<!-- Neutrals -->
#FFFFFF  - Pure White
#EAEAEA  - Light Text
#AAAAAA  - Secondary Text
#888888  - Tertiary Text
#1A1A1A  - Dark Background
#0A0B0F  - Darker Background

<!-- Glass Morphism -->
#10FFFFFF - Subtle white overlay (10% opacity)
#15FFFFFF - Light white overlay (15% opacity)
#08000000 - Subtle black overlay (8% opacity)
```

---

## 🔧 Component Standards

### Buttons

```xml
<Button Style="{StaticResource GlassButtonStyle}"
        Content="Action Text"
        Padding="20,10"
        Click="OnButtonClick">
    <Button.Effect>
        <DropShadowEffect Color="#FF6B3D" BlurRadius="12" 
                          Opacity="0.4" ShadowDepth="0"/>
    </Button.Effect>
</Button>
```

### Cards

```xml
<Border Style="{StaticResource GlassCardStyle}" 
        Margin="0,0,0,15" 
        Padding="20">
    <StackPanel>
        <!-- Card content -->
    </StackPanel>
</Border>
```

### Toggle Switches

```xml
<CheckBox Style="{StaticResource ModernToggleSwitchStyle}"
          IsChecked="{Binding PropertyName}"
          Checked="OnChecked"
          Unchecked="OnUnchecked"/>
```

---

## 🚀 Performance Optimization

### Hardware Acceleration

**Enable on Window root:**
```xml
<Window RenderOptions.BitmapScalingMode="HighQuality"
        RenderOptions.ClearTypeHint="Enabled"
        CacheMode="BitmapCache">
```

### Avoid Over-Nesting

❌ **INCORRECT:**
```xml
<Border>
  <Border>
    <Border>
      <StackPanel>
        <Grid>
          <Border>
            <!-- Too many layers! -->
          </Border>
        </Grid>
      </StackPanel>
    </Border>
  </Border>
</Border>
```

✅ **CORRECT:**
```xml
<Border Background="#10FFFFFF" CornerRadius="12" Padding="20">
    <StackPanel>
        <!-- Direct, efficient structure -->
    </StackPanel>
</Border>
```

### Virtualization for Lists

```xml
<ItemsControl VirtualizingPanel.IsVirtualizing="True"
              VirtualizingPanel.VirtualizationMode="Recycling">
```

---

## 🛡️ Error Prevention

### Common XAML Mistakes to Avoid

1. **Unescaped Ampersands**
   - ❌ `Text="Privacy & Security"`
   - ✅ `Text="Privacy &amp; Security"`

2. **Malformed Comments**
   - ❌ `<!-- Comment -->`  (double dash in middle)
   - ✅ `<!-- Comment -->`

3. **Missing Namespace for x:Class**
   - ❌ `<UserControl><Button Click="OnClick"/></UserControl>`
   - ✅ `<UserControl x:Class="NS.MyControl"><Button Click="OnClick"/></UserControl>`

4. **Invalid ProcessStartInfo Combinations**
   - ❌ `UseShellExecute=false` + `Verb="runas"`
   - ✅ Use our ScriptRunner helper instead

5. **Wrong Thread for UI Updates**
   - ❌ `Task.Run(() => TextBlock.Text = "Hi")`
   - ✅ `Dispatcher.Invoke(() => TextBlock.Text = "Hi")`

---

## 📋 Pre-Commit XAML Validation

**Run these checks before every commit:**

1. **Build Test:**
   ```powershell
   dotnet build --no-incremental
   ```

2. **XAML Validation:**
   - No parsing errors in build output
   - All `&` characters are escaped
   - All comments are properly closed
   - All StaticResource references resolve

3. **Visual Test:**
   - Run the app
   - Navigate to every tab
   - Click all buttons
   - Check Activity Log for errors

4. **Text Sharpness Test:**
   - All text is crisp at 100% DPI
   - All text is crisp at 125% DPI
   - All text is crisp at 150% DPI

---

## 🔍 Debugging XAML Issues

### Build Error: "XML is not valid"

1. Check for unescaped `&` characters
2. Search for `--` inside comments
3. Verify all tags are properly closed
4. Check for mismatched quotes

### Build Error: "Property 'Header' cannot be resolved"

1. Missing xmlns namespace declaration
2. Fragment file without proper root element
3. Use ResourceDictionary for shared styles only

### Runtime Error: "Specified element is already the logical child"

1. Element added to multiple parents
2. Use `x:Shared="False"` on resource if needed

### Text Appears Blurry

1. Add `TextOptions.TextFormattingMode="Display"`
2. Add `RenderOptions.ClearTypeHint="Enabled"`
3. Ensure `UseLayoutRounding="True"` on Window
4. Verify `SnapsToDevicePixels="True"` on containers

---

## 🎯 Windows 10/11 Compatibility

### Safe WPF Features (Works on Both)

- ✅ Basic controls (Button, TextBlock, etc.)
- ✅ Styling and templates
- ✅ Animations (Storyboard, DoubleAnimation)
- ✅ Data binding
- ✅ Commands (ICommand)
- ✅ Resources and ResourceDictionaries

### Windows 11-Specific Features (Use with Fallback)

- ⚠️ Mica/Acrylic backgrounds (check OS version first)
- ⚠️ Rounded window corners (fallback to manual corner radius)

### OS Detection Pattern

```csharp
// Check Windows version
var version = Environment.OSVersion.Version;
bool isWindows11 = version.Major >= 10 && version.Build >= 22000;

if (isWindows11)
{
    // Use Windows 11 features
}
else
{
    // Fallback for Windows 10
}
```

---

## 📦 Project Structure Best Practices

```
ModernOptimizer/
├── MainWindow.xaml              # Main app window
├── MainWindow.xaml.cs           # Main code-behind
├── App.xaml                     # App resources
├── App.xaml.cs                  # App startup logic
├── Themes/
│   └── GlassMorphismTheme.xaml  # Shared styles
├── Helpers/                     # Business logic (no XAML)
├── Models/                      # Data models (no XAML)
├── Assets/                      # Images, sounds, etc.
└── XAML_GUIDELINES.md          # This file
```

**Rules:**
- ❌ No loose XAML fragments (TabItems) in root directory
- ✅ Embed all UI in MainWindow.xaml or proper UserControls
- ✅ Keep styles in Themes/
- ✅ Keep logic in Helpers/

---

## 🚨 Red Flags - Stop and Fix Immediately

1. Build has ANY warnings or errors
2. Text appears blurry at any DPI setting
3. Console shows exceptions during normal operation
4. Memory usage grows over time (memory leak)
5. UI freezes during operations (not using async/await)
6. Null reference exceptions in logs
7. Process start failures in ScriptRunner

---

## ✨ Quality Gates

Before marking a feature "Done":

- [ ] Builds with zero warnings
- [ ] Runs without console errors
- [ ] All buttons work and log to Activity Log
- [ ] Text is sharp on all displays
- [ ] Tested on Windows 10 AND Windows 11
- [ ] Follows this XAML guideline document
- [ ] Code reviewed by another developer (or AI)
- [ ] User-facing errors show toast notifications

---

## 📚 References

- [WPF Documentation](https://docs.microsoft.com/en-us/dotnet/desktop/wpf/)
- [XAML Overview](https://docs.microsoft.com/en-us/dotnet/desktop/wpf/xaml/)
- [WPF Performance Best Practices](https://docs.microsoft.com/en-us/dotnet/desktop/wpf/advanced/optimizing-performance-application-resources)

---

**Document Version:** 1.0  
**Last Updated:** October 30, 2025  
**Authors:** Claude AI & Development Team  
**Status:** Living Document - Update as needed
