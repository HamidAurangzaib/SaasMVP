# Vesper SaaS UI Component Library

## Overview
This document provides developer-friendly specifications for all UI components in the Vesper SaaS design system.

---

## Buttons

### Primary Button
**Use case**: Main call-to-action, important actions

```html
<button class="btn btn-primary btn-md">Get Started</button>
```

**Variants**:
- `btn-sm` - Small (32px height)
- `btn-md` - Medium (40px height) - Default
- `btn-lg` - Large (48px height)

**States**:
- Default: Gradient background, white text
- Hover: Darker gradient, lifted shadow, -1px translateY
- Active: No transform
- Disabled: 50% opacity, no pointer events

**CSS**:
```css
background: linear-gradient(135deg, #06b6d4 0%, #0891b2 100%);
color: white;
border-radius: 8px;
transition: all 200ms;
```

---

### Secondary Button
**Use case**: Secondary actions, cancel buttons

```html
<button class="btn btn-secondary btn-md">Cancel</button>
```

**CSS**:
```css
background: var(--bg-secondary);
color: var(--text-primary);
border: 1px solid var(--border-color);
```

---

### Outline Button
**Use case**: Tertiary actions, alternative CTAs

```html
<button class="btn btn-outline btn-md">Learn More</button>
```

**CSS**:
```css
background: transparent;
color: var(--color-primary-500);
border: 2px solid var(--color-primary-500);
```

---

### Ghost Button
**Use case**: Minimal actions, navigation

```html
<button class="btn btn-ghost btn-md">View Details</button>
```

**CSS**:
```css
background: transparent;
color: var(--text-secondary);
```

---

## Cards

### Basic Card
**Use case**: Content containers, feature cards

```html
<div class="card">
    <h3 class="text-xl font-semibold mb-2">Card Title</h3>
    <p class="text-secondary">Card content goes here</p>
</div>
```

**CSS**:
```css
background: var(--bg-primary);
border-radius: 12px;
padding: 24px;
box-shadow: 0 4px 6px rgba(0,0,0,0.1);
border: 1px solid var(--border-color);
transition: all 200ms;
```

**Hover State**:
```css
box-shadow: 0 10px 15px rgba(0,0,0,0.1);
transform: translateY(-2px);
```

---

### Interactive Card
**Use case**: Clickable cards, asset cards

```html
<div class="card card-interactive">
    <!-- Content -->
</div>
```

**Additional behavior**: Cursor pointer, active state

---

### Pricing Card
**Use case**: Pricing tiers

```html
<div class="pricing-card">
    <div class="pricing-badge">Most Popular</div>
    <div class="pricing-header">
        <h3 class="pricing-plan-name">Plus</h3>
        <div class="pricing-amount">
            <span class="pricing-currency">$</span>
            <span class="pricing-price">79</span>
            <span class="pricing-period">/month</span>
        </div>
    </div>
    <ul class="pricing-features">
        <li class="pricing-feature">
            <span class="pricing-feature-icon">✓</span>
            <span>Feature 1</span>
        </li>
    </ul>
    <button class="btn btn-primary w-full">Choose Plan</button>
</div>
```

---

## Input Fields

### Text Input
**Use case**: Single-line text entry

```html
<div class="form-group">
    <label class="label">Email Address</label>
    <input type="email" class="input" placeholder="you@example.com" />
</div>
```

**CSS**:
```css
width: 100%;
height: 40px;
padding: 0 16px;
border: 1px solid var(--border-color);
border-radius: 8px;
font-size: 16px;
```

**Focus State**:
```css
border-color: var(--border-focus);
box-shadow: 0 0 0 3px rgba(6, 182, 212, 0.1);
```

---

### Large Input
**Use case**: Prominent form fields

```html
<input type="text" class="input input-lg" />
```

**Specs**: 48px height, 20px padding, 18px font-size

---

### Textarea
**Use case**: Multi-line text entry

```html
<textarea class="input" rows="4" placeholder="Your message"></textarea>
```

**Specs**: Min-height 100px, vertical resize only

---

### Select Dropdown
**Use case**: Option selection

```html
<select class="input">
    <option>Option 1</option>
    <option>Option 2</option>
</select>
```

**Features**: Custom arrow icon, no default appearance

---

### Checkbox
**Use case**: Boolean selection

```html
<label class="flex items-center gap-2">
    <input type="checkbox" class="checkbox" />
    <span>I agree to terms</span>
</label>
```

**Specs**: 18x18px, 2px border, 4px border-radius

---

### Radio Button
**Use case**: Single selection from group

```html
<label class="flex items-center gap-2">
    <input type="radio" name="plan" class="radio" />
    <span>Essential Plan</span>
</label>
```

**Specs**: 18x18px, 2px border, full border-radius

---

## Alerts

### Success Alert
```html
<div class="alert alert-success">
    <span>✓</span>
    <span>Operation completed successfully!</span>
</div>
```

---

### Error Alert
```html
<div class="alert alert-error">
    <span>✕</span>
    <span>An error occurred. Please try again.</span>
</div>
```

---

### Warning Alert
```html
<div class="alert alert-warning">
    <span>⚠</span>
    <span>Please review your information.</span>
</div>
```

---

### Info Alert
```html
<div class="alert alert-info">
    <span>ℹ</span>
    <span>Your trial expires in 7 days.</span>
</div>
```

---

## Badges

### Primary Badge
```html
<span class="badge badge-primary">New</span>
```

### Success Badge
```html
<span class="badge badge-success">Active</span>
```

### Warning Badge
```html
<span class="badge badge-warning">Pending</span>
```

---

## Loading Spinner

### Default Spinner
```html
<div class="spinner"></div>
```

**Specs**: 40x40px, 3px border, cyan top border

### Small Spinner
```html
<div class="spinner spinner-sm"></div>
```

**Specs**: 20x20px, 2px border

---

## Navigation

### Top Navigation Bar
```html
<nav class="navbar">
    <div class="navbar-container">
        <a href="/" class="navbar-brand">
            <span>⚡</span>
            <span>Vesper</span>
        </a>
        <ul class="navbar-menu">
            <li><a href="#" class="navbar-link">Features</a></li>
            <li><a href="#" class="navbar-link">Pricing</a></li>
        </ul>
        <div class="navbar-actions">
            <button class="btn btn-primary btn-sm">Sign Up</button>
        </div>
    </div>
</nav>
```

**Specs**:
- Height: 64px
- Sticky positioning
- Backdrop blur effect
- Bottom border + shadow

---

### Sidebar Navigation
```html
<aside class="sidebar">
    <ul class="sidebar-nav">
        <li class="sidebar-item">
            <a href="#" class="sidebar-link active">
                <span>📊</span>
                <span>Dashboard</span>
            </a>
        </li>
        <li class="sidebar-item">
            <a href="#" class="sidebar-link">
                <span>⚙️</span>
                <span>Settings</span>
            </a>
        </li>
    </ul>
</aside>
```

**Specs**:
- Width: 256px
- Fixed position
- Full height
- Right border

---

## Modals

### Basic Modal
```html
<div class="modal-backdrop">
    <div class="modal-content">
        <div class="modal-header">
            <h2 class="modal-title">Modal Title</h2>
            <button class="modal-close">✕</button>
        </div>
        <div class="modal-body">
            <!-- Content -->
        </div>
        <div class="modal-footer">
            <button class="btn btn-secondary">Cancel</button>
            <button class="btn btn-primary">Confirm</button>
        </div>
    </div>
</div>
```

**Specs**:
- Backdrop: Fixed, full screen, 50% black, blur
- Content: Max-width 32rem, 16px border-radius
- Animations: Fade in backdrop, slide up content

---

## Layout Components

### Container
```html
<div class="container">
    <!-- Content -->
</div>
```

**Specs**: Max-width 1280px, auto margins, 24px padding

---

### Grid Layout
```html
<div class="grid grid-cols-3 gap-6">
    <div>Column 1</div>
    <div>Column 2</div>
    <div>Column 3</div>
</div>
```

**Variants**:
- `grid-cols-1` - Single column
- `grid-cols-2` - Two columns
- `grid-cols-3` - Three columns
- `grid-cols-4` - Four columns

---

### Flex Layout
```html
<div class="flex items-center justify-between gap-4">
    <div>Left</div>
    <div>Right</div>
</div>
```

**Utilities**:
- `flex`, `inline-flex`
- `flex-col`, `flex-row`
- `items-center`, `items-start`, `items-end`
- `justify-center`, `justify-between`, `justify-start`, `justify-end`
- `gap-1` through `gap-8`

---

## Typography

### Headings
```html
<h1 class="text-6xl font-bold">Main Heading</h1>
<h2 class="text-4xl font-bold">Section Heading</h2>
<h3 class="text-2xl font-semibold">Subsection</h3>
```

### Body Text
```html
<p class="text-base text-secondary">Regular paragraph text</p>
<p class="text-lg text-primary">Large body text</p>
<p class="text-sm text-tertiary">Small helper text</p>
```

### Text Colors
- `text-primary` - Main text color
- `text-secondary` - Muted text
- `text-tertiary` - Very muted text
- `text-white` - White text

---

## Utility Classes

### Spacing
- Margin: `mt-4`, `mb-6`, `m-auto`
- Padding: `p-4`, `px-6`, `py-2`

### Border Radius
- `rounded-sm` (4px)
- `rounded-lg` (8px)
- `rounded-xl` (12px)
- `rounded-2xl` (16px)
- `rounded-full` (9999px)

### Shadows
- `shadow-sm` - Subtle
- `shadow-md` - Medium
- `shadow-lg` - Large
- `shadow-xl` - Extra large

### Width
- `w-full` - 100%
- `max-w-lg` - Max 32rem
- `max-w-4xl` - Max 56rem

---

## Dark Mode

All components automatically adapt to dark mode when `data-theme="dark"` is set on the `<html>` element.

### Toggle Dark Mode
```html
<ThemeToggle />
```

Or programmatically:
```javascript
toggleTheme(); // Defined in theme.js
```

---

## Accessibility

### Focus States
All interactive elements have visible focus indicators:
```css
:focus-visible {
    outline: 2px solid var(--color-primary-500);
    outline-offset: 2px;
}
```

### Screen Reader Only
```html
<span class="sr-only">Hidden from visual users</span>
```

---

## Responsive Breakpoints

- **Mobile**: < 480px
- **Tablet**: 480px - 768px
- **Desktop**: 768px - 1024px
- **Large Desktop**: > 1024px

### Responsive Utilities
Components automatically adapt at breakpoints. For custom responsive behavior, use media queries:

```css
@media (max-width: 768px) {
    /* Tablet and mobile styles */
}
```

---

## Animation Classes

### Fade In Up
```html
<div class="animate-fade-in-up">Content</div>
```

### Pulse
```html
<div class="animate-pulse">Loading...</div>
```

---

## Integration with Blazor

### Example Component
```razor
@page "/example"

<div class="container">
    <div class="page-header">
        <h1 class="page-title">Page Title</h1>
        <p class="page-subtitle">Page description</p>
    </div>

    <div class="grid grid-cols-3 gap-6">
        @foreach (var item in items)
        {
            <div class="card card-interactive" @onclick="() => SelectItem(item)">
                <h3 class="text-xl font-semibold mb-2">@item.Name</h3>
                <p class="text-secondary">@item.Description</p>
            </div>
        }
    </div>
</div>
```

---

## Best Practices

1. **Use semantic HTML** - Use proper heading hierarchy, lists, etc.
2. **Combine utility classes** - Build complex layouts with simple utilities
3. **Maintain consistency** - Use design tokens for all values
4. **Test dark mode** - Ensure all components work in both themes
5. **Check accessibility** - Test with keyboard navigation and screen readers
6. **Optimize performance** - Use CSS transitions, avoid heavy animations
7. **Mobile-first** - Design for mobile, enhance for desktop

---

## Quick Reference

### Common Patterns

**Hero Section**:
```html
<section class="hero-section">
    <div class="container flex items-center gap-12">
        <div class="hero-content">
            <h1 class="hero-title">Welcome</h1>
            <p class="hero-subtitle">Description</p>
            <button class="btn btn-primary btn-lg">Get Started</button>
        </div>
        <div class="hero-image">
            <img src="..." alt="..." />
        </div>
    </div>
</section>
```

**Dashboard Stats**:
```html
<div class="dashboard-stats">
    <div class="stat-card">
        <div class="stat-label">Total Users</div>
        <div class="stat-value">1,234</div>
        <div class="stat-change positive">+12%</div>
    </div>
</div>
```

**Asset Grid**:
```html
<div class="asset-grid">
    <div class="asset-card">
        <img src="..." class="asset-thumbnail" />
        <div class="asset-content">
            <h3 class="asset-title">Asset Name</h3>
            <p class="asset-description">Description</p>
        </div>
    </div>
</div>
```

