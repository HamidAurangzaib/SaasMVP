# Vesper Design System - Quick Start Guide

## 🚀 Getting Started in 5 Minutes

### 1. The Design System is Already Integrated!

The design system CSS is automatically loaded in `Pages/_Layout.cshtml`:

```html
<link href="css/design-system.css" rel="stylesheet" />
```

No additional setup required! Just start using the classes.

---

## 📦 Most Common Components

### Buttons

```html
<!-- Primary CTA -->
<button class="btn btn-primary btn-md">Get Started</button>

<!-- Secondary action -->
<button class="btn btn-secondary btn-md">Cancel</button>

<!-- Outline style -->
<button class="btn btn-outline btn-md">Learn More</button>

<!-- Minimal style -->
<button class="btn btn-ghost btn-md">View Details</button>

<!-- Sizes: btn-sm (32px), btn-md (40px), btn-lg (48px) -->
```

---

### Cards

```html
<!-- Basic card -->
<div class="card">
    <h3 class="text-xl font-semibold mb-2">Card Title</h3>
    <p class="text-secondary">Card content goes here</p>
</div>

<!-- Interactive card (clickable) -->
<div class="card card-interactive" @onclick="HandleClick">
    <!-- Content -->
</div>
```

---

### Form Inputs

```html
<!-- Text input -->
<div class="form-group">
    <label class="label">Email Address</label>
    <input type="email" class="input" placeholder="you@example.com" />
</div>

<!-- Large input -->
<input type="text" class="input input-lg" placeholder="Large input" />

<!-- Textarea -->
<textarea class="input" rows="4" placeholder="Your message"></textarea>

<!-- Select -->
<select class="input">
    <option>Option 1</option>
    <option>Option 2</option>
</select>

<!-- Checkbox -->
<label class="flex items-center gap-2">
    <input type="checkbox" class="checkbox" />
    <span>I agree to terms</span>
</label>
```

---

### Alerts

```html
<!-- Success -->
<div class="alert alert-success">
    <span>✓</span>
    <span>Success message!</span>
</div>

<!-- Error -->
<div class="alert alert-error">
    <span>✕</span>
    <span>Error message!</span>
</div>

<!-- Warning -->
<div class="alert alert-warning">
    <span>⚠</span>
    <span>Warning message!</span>
</div>

<!-- Info -->
<div class="alert alert-info">
    <span>ℹ</span>
    <span>Info message!</span>
</div>
```

---

### Loading Spinner

```html
<!-- Default spinner -->
<div class="spinner"></div>

<!-- Small spinner -->
<div class="spinner spinner-sm"></div>
```

---

## 🎨 Utility Classes Cheat Sheet

### Layout

```html
<!-- Container (max-width 1280px, centered) -->
<div class="container">...</div>

<!-- Flexbox -->
<div class="flex items-center justify-between gap-4">...</div>
<div class="flex flex-col gap-6">...</div>

<!-- Grid -->
<div class="grid grid-cols-3 gap-6">...</div>
<div class="grid grid-cols-2 gap-4">...</div>
```

---

### Spacing

```html
<!-- Margin -->
<div class="mt-4">Margin top 16px</div>
<div class="mb-6">Margin bottom 24px</div>
<div class="m-auto">Margin auto (center)</div>

<!-- Padding -->
<div class="p-4">Padding 16px all sides</div>
<div class="px-6">Padding left/right 24px</div>
<div class="py-2">Padding top/bottom 8px</div>

<!-- Gap (for flex/grid) -->
<div class="flex gap-2">8px gap</div>
<div class="flex gap-4">16px gap</div>
<div class="flex gap-6">24px gap</div>
```

**Spacing Scale**: 1=4px, 2=8px, 3=12px, 4=16px, 5=20px, 6=24px, 8=32px, 10=40px, 12=48px

---

### Typography

```html
<!-- Text Sizes -->
<h1 class="text-6xl">60px - Hero</h1>
<h2 class="text-4xl">36px - Page Title</h2>
<h3 class="text-2xl">24px - Section</h3>
<p class="text-base">16px - Body (default)</p>
<p class="text-sm">14px - Small</p>

<!-- Font Weights -->
<span class="font-normal">400 - Normal</span>
<span class="font-medium">500 - Medium</span>
<span class="font-semibold">600 - Semibold</span>
<span class="font-bold">700 - Bold</span>

<!-- Text Colors -->
<p class="text-primary">Main text color</p>
<p class="text-secondary">Muted text</p>
<p class="text-tertiary">Very muted</p>

<!-- Text Alignment -->
<p class="text-left">Left aligned</p>
<p class="text-center">Center aligned</p>
<p class="text-right">Right aligned</p>
```

---

### Colors

```html
<!-- Background -->
<div class="bg-primary">Primary background</div>
<div class="bg-secondary">Secondary background</div>

<!-- Text -->
<span class="text-primary">Primary text</span>
<span class="text-secondary">Secondary text</span>
```

---

### Borders

```html
<!-- Border Radius -->
<div class="rounded-sm">4px radius</div>
<div class="rounded-lg">8px radius</div>
<div class="rounded-xl">12px radius</div>
<div class="rounded-2xl">16px radius</div>
<div class="rounded-full">Full radius (circle/pill)</div>
```

---

### Shadows

```html
<div class="shadow-sm">Subtle shadow</div>
<div class="shadow-md">Medium shadow</div>
<div class="shadow-lg">Large shadow</div>
<div class="shadow-xl">Extra large shadow</div>
```

---

### Width & Height

```html
<div class="w-full">100% width</div>
<div class="h-full">100% height</div>
<div class="max-w-lg">Max width 32rem</div>
<div class="max-w-4xl">Max width 56rem</div>
```

---

## 🌓 Dark Mode

### Add Theme Toggle to Any Page

```razor
<ThemeToggle />
```

### Toggle Programmatically

```javascript
toggleTheme(); // Switches between light/dark
```

### Check Current Theme

```javascript
const theme = document.documentElement.getAttribute('data-theme');
// Returns 'light' or 'dark'
```

---

## 📱 Responsive Design

The design system is **mobile-first** and automatically responsive!

### Breakpoints
- **Mobile**: < 480px
- **Tablet**: 480-768px
- **Desktop**: 768-1024px
- **Large**: > 1024px

### Common Responsive Patterns

```html
<!-- Grid that adapts -->
<div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
    <!-- Automatically: 1 col mobile, 2 cols tablet, 3 cols desktop -->
</div>

<!-- Stack on mobile, row on desktop -->
<div class="flex flex-col md:flex-row gap-4">
    <!-- Stacks vertically on mobile, horizontal on desktop -->
</div>
```

---

## 🎯 Common Page Patterns

### Landing Page Hero

```html
<section class="hero-section">
    <div class="container flex items-center gap-12">
        <div class="hero-content">
            <h1 class="hero-title">Welcome to Vesper</h1>
            <p class="hero-subtitle">Build amazing SaaS products</p>
            <button class="btn btn-primary btn-lg">Get Started</button>
        </div>
        <div class="hero-image">
            <img src="/images/hero.svg" alt="Hero" />
        </div>
    </div>
</section>
```

---

### Features Section

```html
<section class="features-section">
    <div class="container">
        <div class="section-header">
            <h2 class="section-title">Features</h2>
            <p class="section-subtitle">Everything you need</p>
        </div>
        <div class="features-grid">
            <div class="feature-card">
                <div class="feature-icon">📊</div>
                <h3 class="feature-title">Analytics</h3>
                <p class="feature-description">Track your metrics</p>
            </div>
            <!-- More features... -->
        </div>
    </div>
</section>
```

---

### Dashboard Stats

```html
<div class="dashboard-stats">
    <div class="stat-card">
        <div class="stat-label">Total Users</div>
        <div class="stat-value">1,234</div>
        <div class="stat-change positive">+12%</div>
    </div>
    <div class="stat-card">
        <div class="stat-label">Revenue</div>
        <div class="stat-value">$45,678</div>
        <div class="stat-change positive">+8%</div>
    </div>
</div>
```

---

### Asset Grid

```html
<div class="asset-grid">
    @foreach (var asset in assets)
    {
        <div class="asset-card" @onclick="() => ViewAsset(asset.Id)">
            <img src="@asset.ImageUrl" class="asset-thumbnail" alt="@asset.Name" />
            <div class="asset-content">
                <h3 class="asset-title">@asset.Name</h3>
                <p class="asset-description">@asset.Description</p>
                <div class="asset-meta">
                    <span class="badge badge-primary">@asset.Category</span>
                    <span class="text-sm text-secondary">@asset.Date</span>
                </div>
            </div>
        </div>
    }
</div>
```

---

### Search Bar with Filters

```html
<div class="search-bar">
    <input type="search" class="search-input input" placeholder="Search assets..." />
    <button class="btn btn-primary">Search</button>
</div>

<div class="filter-group">
    <button class="filter-chip active">All</button>
    <button class="filter-chip">Charts</button>
    <button class="filter-chip">Indicators</button>
    <button class="filter-chip">Strategies</button>
</div>
```

---

### Modal

```html
@if (showModal)
{
    <div class="modal-backdrop" @onclick="CloseModal">
        <div class="modal-content" @onclick:stopPropagation>
            <div class="modal-header">
                <h2 class="modal-title">Modal Title</h2>
                <button class="modal-close" @onclick="CloseModal">✕</button>
            </div>
            <div class="modal-body">
                <p>Modal content goes here</p>
            </div>
            <div class="flex justify-end gap-3 mt-6">
                <button class="btn btn-secondary" @onclick="CloseModal">Cancel</button>
                <button class="btn btn-primary" @onclick="Confirm">Confirm</button>
            </div>
        </div>
    </div>
}
```

---

## 🎨 Color Reference

### Primary Colors
- `--color-primary-500`: #06b6d4 (Cyan)
- `--color-accent-500`: #3b82f6 (Blue)

### Semantic Colors
- `--color-success-500`: #10b981 (Green)
- `--color-warning-500`: #f59e0b (Amber)
- `--color-error-500`: #ef4444 (Red)

### Neutral Colors
- `--text-primary`: Slate 900 (light) / Slate 50 (dark)
- `--text-secondary`: Slate 600 (light) / Slate 300 (dark)
- `--bg-primary`: White (light) / Slate 900 (dark)
- `--bg-secondary`: Slate 50 (light) / Slate 800 (dark)

---

## ✅ Accessibility Checklist

- ✅ Use semantic HTML (`<button>`, `<nav>`, `<main>`, etc.)
- ✅ Add `alt` text to all images
- ✅ Use `<label>` for all form inputs
- ✅ Ensure 4.5:1 contrast ratio for text
- ✅ Make all interactive elements keyboard accessible
- ✅ Use `:focus-visible` for focus indicators (automatic)
- ✅ Add ARIA labels where needed

---

## 🔧 Customization

### Change Primary Color

Edit `wwwroot/css/design-system.css`:

```css
:root {
    --color-primary-500: #your-color; /* Change this */
}
```

### Change Font

Edit `Pages/_Layout.cshtml`:

```html
<link href="https://fonts.googleapis.com/css2?family=YourFont:wght@400;500;600;700&display=swap" rel="stylesheet">
```

Then edit `design-system.css`:

```css
:root {
    --font-sans: 'YourFont', sans-serif;
}
```

---

## 📚 Full Documentation

- **DESIGN_SYSTEM.md** - Complete design system overview
- **UI_COMPONENTS.md** - All components with code examples
- **VISUAL_DESIGN_SPEC.md** - Visual specifications and guidelines
- **DESIGN_SYSTEM_IMPLEMENTATION.md** - Implementation details

---

## 💡 Pro Tips

1. **Combine utilities** - Build complex layouts with simple classes
2. **Use design tokens** - Reference CSS variables for consistency
3. **Test dark mode** - Always check both themes
4. **Mobile-first** - Design for mobile, enhance for desktop
5. **Accessibility first** - Use semantic HTML and proper labels
6. **Keep it simple** - Don't over-complicate, use existing components

---

## 🆘 Common Issues

### Theme not switching?
Make sure `theme.js` is loaded in `_Layout.cshtml`

### Styles not applying?
Check that `design-system.css` is loaded before `app.css`

### Dark mode flashing?
Ensure `theme.js` runs before page render (in `<head>`)

### Responsive not working?
Check viewport meta tag: `<meta name="viewport" content="width=device-width, initial-scale=1.0" />`

---

## 🎉 You're Ready!

Start building beautiful, accessible, responsive pages with the Vesper design system!

**Quick Example**:

```razor
@page "/example"

<div class="container">
    <div class="page-header">
        <h1 class="page-title">My Page</h1>
        <p class="page-subtitle">Page description</p>
    </div>

    <div class="grid grid-cols-3 gap-6">
        <div class="card">
            <h3 class="text-xl font-semibold mb-2">Card 1</h3>
            <p class="text-secondary mb-4">Description</p>
            <button class="btn btn-primary w-full">Action</button>
        </div>
        <!-- More cards... -->
    </div>
</div>
```

That's it! Happy coding! 🚀

