# SmartUBK Theme System

## Overview
This application includes two beautiful theme configurations:
- **Light Theme**: Blue-based color scheme
- **Dark Theme**: Purple-based color scheme

## How to Switch Themes

### Method 1: Edit App.xaml
Open `SmartUBK\App.xaml` and modify the theme references:

#### For Light Theme (Default):
```xml
<ResourceDictionary Source="Resources/Styles/LightTheme.xaml" />
<!-- <ResourceDictionary Source="Resources/Styles/DarkTheme.xaml" /> -->
```

#### For Dark Theme:
```xml
<!-- <ResourceDictionary Source="Resources/Styles/LightTheme.xaml" /> -->
<ResourceDictionary Source="Resources/Styles/DarkTheme.xaml" />
```

## Theme Color Reference

### Light Theme (Blue)
| Element | Color | Hex Code |
|---------|-------|----------|
| Primary | Blue | `#3498DB` |
| Primary Dark | Dark Blue | `#2980B9` |
| Page Background | Light Gray | `#F8F9FA` |
| Table Header | Dark Blue | `#2980B9` |
| Table Header Text | White | `#FFFFFF` |
| Table Row Even | Light Blue | `#EBF5FB` |
| Table Row Odd | White | `#FFFFFF` |
| Table Text | Dark Gray | `#2C3E50` |
| Table Border | Light Blue | `#AED6F1` |
| Search Text | Dark Gray | `#2C3E50` |
| Search Placeholder | Gray | `#95A5A6` |
| Search Border | Blue | `#3498DB` |

### Dark Theme (Purple)
| Element | Color | Hex Code |
|---------|-------|----------|
| Primary | Purple | `#9B59B6` |
| Primary Dark | Dark Purple | `#8E44AD` |
| Page Background | Dark | `#1A1A2E` |
| Table Header | Dark Purple | `#8E44AD` |
| Table Header Text | White | `#FFFFFF` |
| Table Row Even | Dark Blue | `#1E2A47` |
| Table Row Odd | Dark Blue-Gray | `#16213E` |
| Table Text | Light Gray | `#E0E0E0` |
| Table Border | Purple | `#9B59B6` |
| Search Text | White | `#FFFFFF` |
| Search Placeholder | Gray | `#B0B0B0` |
| Search Border | Purple | `#9B59B6` |

## Theme Files Location
- Light Theme: `SmartUBK\Resources\Styles\LightTheme.xaml`
- Dark Theme: `SmartUBK\Resources\Styles\DarkTheme.xaml`

## Customization
You can customize any color by editing the theme XAML files. Each color is defined with a key that is used throughout the application:

```xml
<Color x:Key="ThemePrimary">#YourColorHere</Color>
```

## Features
- ? Complete theme system with semantic color keys
- ? Easy theme switching via App.xaml
- ? Consistent colors across all UI elements
- ? Professional color palettes
- ? High contrast for readability
- ? Modern, clean design

## Real-time Search
The search functionality works in real-time:
- Type in any search box to instantly filter results
- Click/focus on a search box to automatically clear other search boxes
- Uses fuzzy matching algorithm for intelligent search results

## MVVM Architecture
All business logic is in the ViewModel, following proper MVVM patterns.
