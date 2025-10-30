# Contributing to Vera Optimizer

Thank you for your interest in contributing to Vera Optimizer! We welcome contributions from the community to help make this tool even better.

## 🌟 How to Contribute

### Reporting Bugs
1. **Check existing issues** to see if your bug has already been reported
2. **Create a new issue** with:
   - Clear, descriptive title
   - Steps to reproduce the bug
   - Expected vs actual behavior
   - Your Windows version and system specifications
   - Screenshots if applicable

### Suggesting Features
1. **Open an issue** with the `enhancement` label
2. Clearly describe:
   - The feature you'd like to see
   - Why it would be beneficial
   - Any potential implementation ideas

### Pull Requests

#### Setting Up Development Environment
1. **Prerequisites**:
   - Windows 10/11
   - .NET 8 SDK
   - Visual Studio 2022 or VS Code with C# extension
   - Git

2. **Clone and Setup**:
   ```bash
   git clone https://github.com/YourUsername/vera-optimizer.git
   cd vera-optimizer
   dotnet restore
   dotnet build
   ```

3. **Running the Application**:
   ```bash
   dotnet run
   ```
   Or press F5 in Visual Studio

#### Code Guidelines
- **Code Style**: Follow C# conventions and keep code clean and readable
- **Comments**: Add comments for complex logic
- **Error Handling**: Always implement proper try-catch blocks for system operations
- **Testing**: Test your changes on both Windows 10 and 11 if possible
- **Administrator Rights**: Remember that system modifications require admin privileges

#### Pull Request Process
1. **Fork the repository** and create a new branch:
   ```bash
   git checkout -b feature/your-feature-name
   ```

2. **Make your changes**:
   - Write clean, maintainable code
   - Follow existing code patterns
   - Add comments where necessary

3. **Test thoroughly**:
   - Test all affected features
   - Ensure no regressions
   - Verify the app runs without errors

4. **Commit your changes**:
   ```bash
   git add .
   git commit -m "Add: Brief description of your changes"
   ```

5. **Push to your fork**:
   ```bash
   git push origin feature/your-feature-name
   ```

6. **Open a Pull Request**:
   - Provide a clear title and description
   - Reference any related issues
   - Include screenshots for UI changes
   - List what you tested

### Commit Message Convention
Use clear, descriptive commit messages:
- `Add:` for new features
- `Fix:` for bug fixes
- `Update:` for updates to existing features
- `Refactor:` for code refactoring
- `Docs:` for documentation changes
- `Style:` for formatting changes

Examples:
```
Add: Optimization score calculation with real-time metrics
Fix: Startup manager not detecting all startup items
Update: Improve UI responsiveness on Stats page
```

## 🎨 UI/UX Guidelines

### Design Principles
- **Modern Glassmorphism**: Maintain the glass-effect aesthetic
- **Consistency**: Match existing UI patterns and colors
- **Clarity**: Make features intuitive and easy to understand
- **Responsiveness**: Ensure smooth animations and transitions
- **Accessibility**: Use appropriate contrast ratios and font sizes

### Color Palette
```
Primary:     #FF6B3D (Orange)
Secondary:   #00D9FF (Cyan)
Accent:      #FF3D9D (Pink)
Success:     #27C93F (#00E676 alternate)
Warning:     #FFD600
Error:       #FF3D3D
Background:  #0A0E1A
Surface:     #141824
Text:        #FFFFFF / #B0B0B0
```

## 🔧 Feature Development

### Adding New Optimizations
1. Add the optimization method to `OptimizationHelper.cs`
2. Create UI toggle in appropriate XAML section
3. Add event handler in `MainWindow.xaml.cs`
4. Save setting in `Settings.cs`
5. Add logging for the operation
6. Update optimization score calculation if applicable
7. Test thoroughly with admin privileges

### Adding New Tabs
1. Add navigation button in sidebar (MainWindow.xaml)
2. Create new TabItem with appropriate index
3. Add navigation method in code-behind
4. Update other tab indices if necessary
5. Implement tab content with proper styling

## 📝 Documentation

- Update README.md for new features
- Add comments to complex code sections
- Update FEATURES.txt for significant additions
- Create/update wiki pages for detailed guides

## ⚠️ Important Notes

### Security
- Never commit sensitive information (API keys, passwords, etc.)
- Be cautious with registry modifications
- Always test system changes thoroughly
- Provide clear warnings for potentially dangerous operations

### Testing Checklist
Before submitting a PR, ensure:
- [ ] Code compiles without errors
- [ ] No runtime exceptions
- [ ] UI renders correctly
- [ ] All buttons and toggles work
- [ ] Settings persist correctly
- [ ] Activity log shows appropriate messages
- [ ] Admin privileges work properly
- [ ] Tested on fresh Windows install (if possible)

## 🤝 Community

### Code of Conduct
- Be respectful and constructive
- Welcome newcomers
- Focus on the code, not the person
- Help others learn and grow

### Getting Help
- Check existing documentation first
- Search closed issues for similar problems
- Ask questions in discussions
- Tag maintainers if stuck

## 📜 License

By contributing, you agree that your contributions will be licensed under the MIT License.

## 🙏 Recognition

Contributors will be:
- Listed in CONTRIBUTORS.md
- Credited in release notes
- Recognized in the community

Thank you for helping make Vera Optimizer better! 🚀
