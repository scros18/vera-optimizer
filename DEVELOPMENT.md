# Development Guidelines for Vera Optimizer

## 🚫 Known Issues & Restrictions

### WPF XAML Limitations

#### LetterSpacing Property
**DO NOT USE `LetterSpacing` in XAML TextBlock elements!**

```xml
<!-- ❌ WRONG - Will cause compilation error -->
<TextBlock Text="VERA OPTIMIZER" LetterSpacing="1"/>

<!-- ✅ CORRECT - No LetterSpacing property -->
<TextBlock Text="VERA OPTIMIZER" FontWeight="Bold"/>
```

**Reason:** The `LetterSpacing` property does not exist in the WPF XAML namespace. It will cause:
- Build Error: `MC3072: The property 'LetterSpacing' does not exist in XML namespace`
- Project will fail to compile

**Alternative:** Use font properties like FontWeight, FontSize, or custom fonts with wider character spacing.

---

## 🎨 UI/UX Best Practices

### Animations
- Use `CubicEase` easing functions for smooth, natural motion
- Keep animation durations between 150-300ms for responsiveness
- Always provide exit animations to reverse enter animations
- Use `RenderTransform` for scale/translate animations (GPU accelerated)

### Performance
- Avoid heavy drop shadows on frequently updated elements
- Use transparent colors instead of black shadows
- Keep BlurEffect radius under 60 for good performance
- Limit nested transparency layers (max 3-4 levels)

### Glassmorphism Effects
```xml
<!-- Recommended glass card pattern -->
<Border Background="#12FFFFFF"
        BorderBrush="#25FFFFFF"
        BorderThickness="1"
        CornerRadius="16">
    <!-- Content here -->
</Border>
```

---

## 🔧 Code Standards

### XAML
- Always use explicit namespaces
- Keep CornerRadius consistent (12-20px range)
- Use resource keys for colors and brushes
- Avoid inline styles - use Style resources

### C#
- Always include try-catch for system operations
- Log all optimization actions to activity log
- Save settings after each change
- Use async/await for long operations

### Git Workflow
1. Test all changes locally before committing
2. Ensure project builds without errors
3. Test on both Windows 10 and 11 if possible
4. Update documentation for new features

---

## 📝 Commit Message Format

```
Type: Brief description

- Detailed point 1
- Detailed point 2
```

**Types:**
- `Add:` New features
- `Fix:` Bug fixes
- `Update:` Improvements to existing features
- `Refactor:` Code restructuring
- `Docs:` Documentation only
- `Style:` UI/UX changes

---

## ⚠️ Common Pitfalls

1. **Window Content Structure**
   - Root must be single element (Grid or Border)
   - Use Grid for multiple background layers
   - Don't nest too many Borders

2. **Toast Notifications**
   - Must adjust for root element type
   - Use Panel.ZIndex=10000 for top layer
   - Always check Content cast type

3. **Settings Persistence**
   - Save after every toggle change
   - Load on app startup
   - Handle missing settings file gracefully

4. **Administrator Privileges**
   - Required for registry modifications
   - Check on app startup
   - Provide clear error messages

---

## 🧪 Testing Checklist

Before submitting PR:
- [ ] App compiles without errors
- [ ] App runs without crashes
- [ ] All buttons/toggles work
- [ ] Settings persist correctly
- [ ] Activity log shows actions
- [ ] Admin privileges detected
- [ ] UI animations smooth
- [ ] No console errors

---

## 📚 Resources

- [WPF Documentation](https://docs.microsoft.com/en-us/dotnet/desktop/wpf/)
- [XAML Syntax Guide](https://docs.microsoft.com/en-us/dotnet/desktop/wpf/xaml/)
- [Windows Registry Guide](https://docs.microsoft.com/en-us/windows/win32/sysinfo/registry)

---

**Last Updated:** October 30, 2025
