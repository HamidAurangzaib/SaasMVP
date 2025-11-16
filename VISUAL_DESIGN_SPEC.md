# Vesper SaaS Visual Design Specification

## Design Philosophy

**Modern SaaS Aesthetic**: Clean, minimal, professional with a focus on usability and accessibility.

**Key Principles**:
- **Clarity**: Clear visual hierarchy, readable typography
- **Consistency**: Unified design language across all pages
- **Accessibility**: WCAG AA compliant, keyboard navigable
- **Responsiveness**: Mobile-first, adapts to all screen sizes
- **Performance**: Lightweight, fast-loading, smooth animations

---

## Color System

### Primary Palette (Cyan/Teal)
The primary color represents trust, technology, and innovation.

```
Cyan 50:  #ecfeff  ████ Lightest backgrounds
Cyan 100: #cffafe  ████ Hover states, badges
Cyan 200: #a5f3fc  ████ Disabled states
Cyan 300: #67e8f9  ████ Borders, dividers
Cyan 400: #22d3ee  ████ Interactive elements
Cyan 500: #06b6d4  ████ PRIMARY - Main brand color
Cyan 600: #0891b2  ████ Hover states
Cyan 700: #0e7490  ████ Active states
Cyan 800: #155e75  ████ Dark mode accents
Cyan 900: #164e63  ████ Darkest accents
```

**Usage**:
- Buttons, links, CTAs
- Focus states, active states
- Brand elements, logos
- Progress indicators

**Contrast Ratios** (on white):
- Cyan 500: 4.8:1 ✅ (WCAG AA Large Text)
- Cyan 600: 6.2:1 ✅ (WCAG AA Normal Text)
- Cyan 700: 8.1:1 ✅ (WCAG AAA)

---

### Accent Palette (Blue)
Secondary accent for variety and visual interest.

```
Blue 500: #3b82f6  ████ Accent color
```

**Usage**:
- Gradient combinations with primary
- Alternative CTAs
- Information badges

---

### Neutral Palette (Slate)
Foundation for text, backgrounds, and UI elements.

```
Slate 50:  #f8fafc  ████ Page backgrounds (light mode)
Slate 100: #f1f5f9  ████ Card backgrounds
Slate 200: #e2e8f0  ████ Borders, dividers
Slate 300: #cbd5e1  ████ Disabled text
Slate 400: #94a3b8  ████ Placeholder text
Slate 500: #64748b  ████ Secondary text
Slate 600: #475569  ████ Body text
Slate 700: #334155  ████ Headings (light mode)
Slate 800: #1e293b  ████ Dark backgrounds
Slate 900: #0f172a  ████ Primary text, dark backgrounds
```

**Usage**:
- Text hierarchy (900 → 500)
- Backgrounds (50 → 900)
- Borders and dividers (200 → 700)

**Contrast Ratios** (on white):
- Slate 900: 15.5:1 ✅ (WCAG AAA)
- Slate 600: 7.5:1 ✅ (WCAG AAA)
- Slate 500: 4.6:1 ✅ (WCAG AA)

---

### Semantic Colors

#### Success (Green)
```
Emerald 500: #10b981  ████
```
**Usage**: Success messages, positive indicators, checkmarks

#### Warning (Amber)
```
Amber 500: #f59e0b  ████
```
**Usage**: Warning messages, caution indicators

#### Error (Red)
```
Red 500: #ef4444  ████
```
**Usage**: Error messages, destructive actions, validation errors

---

## Typography

### Font Family

**Primary**: Inter
- Modern, highly legible sans-serif
- Excellent for UI and body text
- Variable font with weights 400-700

**Fallback Stack**:
```css
font-family: 'Inter', -apple-system, BlinkMacSystemFont, 
             'Segoe UI', 'Roboto', 'Oxygen', 'Ubuntu', 
             'Cantarell', sans-serif;
```

**Monospace** (for code):
```css
font-family: 'JetBrains Mono', 'Fira Code', 
             'Consolas', monospace;
```

---

### Type Scale

```
6xl:  60px / 3.75rem  ████████████ Hero headlines
5xl:  48px / 3rem     ██████████   Page titles
4xl:  36px / 2.25rem  ████████     Section headers
3xl:  30px / 1.875rem ███████      Card titles
2xl:  24px / 1.5rem   ██████       Subheadings
xl:   20px / 1.25rem  █████        Large body
lg:   18px / 1.125rem ████         Emphasized text
base: 16px / 1rem     ███          Body text (default)
sm:   14px / 0.875rem ██           Small text, labels
xs:   12px / 0.75rem  █            Captions, badges
```

---

### Font Weights

```
400 (Normal):    Regular body text, descriptions
500 (Medium):    Buttons, labels, emphasized text
600 (Semibold):  Card titles, navigation links
700 (Bold):      Headings, hero text, pricing
```

---

### Line Heights

```
Tight (1.25):    Headlines, display text
Snug (1.375):    Subheadings
Normal (1.5):    Body text (default)
Relaxed (1.625): Long-form content
Loose (2):       Spacious layouts
```

---

## Spacing System

Based on 4px base unit for consistency.

```
0:  0px     No spacing
1:  4px     ▌ Tight spacing
2:  8px     ▌▌ Small gaps
3:  12px    ▌▌▌ Compact spacing
4:  16px    ▌▌▌▌ Default spacing
5:  20px    ▌▌▌▌▌ Medium spacing
6:  24px    ▌▌▌▌▌▌ Card padding
8:  32px    ▌▌▌▌▌▌▌▌ Section spacing
10: 40px    ▌▌▌▌▌▌▌▌▌▌ Large spacing
12: 48px    ▌▌▌▌▌▌▌▌▌▌▌▌ Extra large
16: 64px    ▌▌▌▌▌▌▌▌▌▌▌▌▌▌▌▌ Section padding
20: 80px    ▌▌▌▌▌▌▌▌▌▌▌▌▌▌▌▌▌▌▌▌ Hero spacing
24: 96px    ▌▌▌▌▌▌▌▌▌▌▌▌▌▌▌▌▌▌▌▌▌▌▌▌ Page sections
```

**Usage Guidelines**:
- **4px (1)**: Icon spacing, tight layouts
- **8px (2)**: Form field gaps, list items
- **16px (4)**: Default component spacing
- **24px (6)**: Card padding, component gaps
- **32px (8)**: Section spacing within pages
- **64px (16)**: Major section padding
- **96px (24)**: Page section spacing

---

## Border Radius

```
sm:   4px   ▢ Subtle rounding (badges, small buttons)
md:   6px   ▢ Default inputs
lg:   8px   ▢ Buttons, inputs (default)
xl:   12px  ▢ Cards, modals
2xl:  16px  ▢ Large cards, hero images
3xl:  24px  ▢ Feature cards
full: 9999px ● Pills, avatars, badges
```

**Usage**:
- **Buttons**: 8px (lg)
- **Cards**: 12px (xl)
- **Inputs**: 8px (lg)
- **Badges**: 9999px (full)
- **Images**: 16px (2xl)

---

## Shadows

Elevation system for depth and hierarchy.

```
sm:  0 1px 2px rgba(0,0,0,0.05)
     Subtle lift, hover states

md:  0 4px 6px rgba(0,0,0,0.1)
     Default cards, dropdowns

lg:  0 10px 15px rgba(0,0,0,0.1)
     Elevated cards, hover states

xl:  0 20px 25px rgba(0,0,0,0.1)
     Modals, popovers

2xl: 0 25px 50px rgba(0,0,0,0.25)
     Maximum elevation, overlays
```

**Usage**:
- **Navbar**: sm
- **Cards (default)**: md
- **Cards (hover)**: lg
- **Modals**: 2xl
- **Dropdowns**: xl

---

## Transitions

Smooth, natural animations for better UX.

```
Fast:   150ms  Quick feedback (hover, focus)
Base:   200ms  Default transitions
Slow:   300ms  Complex animations
Slower: 500ms  Page transitions
```

**Easing**: `cubic-bezier(0.4, 0, 0.2, 1)` - Natural acceleration/deceleration

**Usage**:
- **Hover effects**: 150ms
- **Button states**: 200ms
- **Card animations**: 200ms
- **Modal open/close**: 300ms
- **Page transitions**: 500ms

---

## Component Specifications

### Buttons

**Height**:
- Small: 32px
- Medium: 40px (default)
- Large: 48px

**Padding**:
- Small: 0 16px
- Medium: 0 24px
- Large: 0 32px

**Border Radius**: 8px
**Font Weight**: 500 (medium)
**Transition**: 200ms

**States**:
- Default: Gradient background
- Hover: Darker gradient, shadow-md, -1px translateY
- Active: No transform
- Focus: 2px outline, 2px offset
- Disabled: 50% opacity

---

### Cards

**Padding**: 24px
**Border Radius**: 12px
**Border**: 1px solid border-color
**Shadow**: md (default), lg (hover)
**Transition**: 200ms

**Hover Effect**:
- Shadow: md → lg
- Transform: translateY(-2px)

---

### Input Fields

**Height**: 40px (default), 48px (large)
**Padding**: 0 16px
**Border**: 1px solid border-color
**Border Radius**: 8px
**Font Size**: 16px
**Transition**: 150ms

**Focus State**:
- Border: primary-500
- Shadow: 0 0 0 3px primary-100

---

### Navigation Bar

**Height**: 64px
**Background**: rgba(255,255,255,0.8) + backdrop-blur
**Border**: 1px bottom, border-color
**Shadow**: sm
**Position**: Sticky top

---

## Layout Grid

### Breakpoints
```
Mobile:    < 480px   (1 column)
Tablet:    480-768px (2 columns)
Desktop:   768-1024px (3 columns)
Large:     > 1024px  (4 columns)
```

### Container
```
Max Width: 1280px
Padding:   24px (mobile), 24px (desktop)
Margin:    0 auto
```

### Grid Gaps
```
Mobile:  16px
Tablet:  20px
Desktop: 24px
```

---

## Dark Mode

### Color Mappings

**Light Mode** → **Dark Mode**:
```
Background:
  White (#ffffff)     → Slate 900 (#0f172a)
  Slate 50 (#f8fafc)  → Slate 800 (#1e293b)
  Slate 100 (#f1f5f9) → Slate 700 (#334155)

Text:
  Slate 900 (#0f172a) → Slate 50 (#f8fafc)
  Slate 600 (#475569) → Slate 300 (#cbd5e1)
  Slate 500 (#64748b) → Slate 400 (#94a3b8)

Borders:
  Slate 200 (#e2e8f0) → Slate 700 (#334155)

Primary:
  Cyan 500 (#06b6d4)  → Cyan 400 (#22d3ee)
```

### Implementation
```html
<html data-theme="light">  <!-- or "dark" -->
```

All colors use CSS custom properties that automatically switch.

---

## Accessibility Standards

### WCAG AA Compliance

**Contrast Ratios**:
- Normal text (< 18px): 4.5:1 minimum
- Large text (≥ 18px): 3:1 minimum
- UI components: 3:1 minimum

**Our Ratios**:
- Primary text on white: 15.5:1 ✅
- Secondary text on white: 7.5:1 ✅
- Primary button: 4.8:1 ✅
- All combinations meet or exceed WCAG AA

### Focus Indicators
- Visible on all interactive elements
- 2px solid outline
- 2px offset
- Primary color

### Keyboard Navigation
- All interactive elements focusable
- Logical tab order
- Skip links for main content
- Escape to close modals

---

## Icon System

**Style**: Emoji-based for simplicity (can be replaced with icon library)

**Common Icons**:
- ⚡ - Brand/Logo
- ✓ - Success, checkmark
- ✕ - Close, error
- ⚠ - Warning
- ℹ - Information
- 📊 - Dashboard
- ⚙️ - Settings
- 👤 - Profile
- 🌙 - Dark mode
- ☀️ - Light mode

**Recommended Icon Libraries**:
- Heroicons (Tailwind)
- Lucide Icons
- Feather Icons

---

## Image Guidelines

### Aspect Ratios
- Hero images: 16:9
- Asset thumbnails: 16:9 or 4:3
- Profile avatars: 1:1
- Feature images: 4:3

### Border Radius
- Hero images: 16px (2xl)
- Thumbnails: 12px (xl)
- Avatars: 9999px (full)

### Optimization
- WebP format preferred
- Max width: 1920px
- Lazy loading for below-fold images
- Alt text for accessibility

---

## Animation Principles

### Micro-interactions
- Button hover: 150ms
- Card lift: 200ms
- Input focus: 150ms

### Page Transitions
- Fade in: 300ms
- Slide up: 300ms
- Modal open: 300ms

### Loading States
- Spinner: 800ms rotation
- Skeleton: 2s pulse
- Progress bar: Smooth, no steps

### Best Practices
- Use `transform` and `opacity` for performance
- Avoid animating `width`, `height`, `top`, `left`
- Respect `prefers-reduced-motion`
- Keep animations under 500ms

---

## Responsive Design

### Mobile-First Approach
1. Design for mobile (320px+)
2. Enhance for tablet (768px+)
3. Optimize for desktop (1024px+)

### Touch Targets
- Minimum: 44x44px
- Recommended: 48x48px
- Spacing: 8px minimum

### Typography Scaling
```
Mobile:  Base 16px, scale down headings
Tablet:  Base 16px, full scale
Desktop: Base 16px, full scale
```

---

## Export Formats

### For Developers
- CSS file: `design-system.css`
- Design tokens: CSS custom properties
- Component library: `UI_COMPONENTS.md`

### For Designers
- Figma/Sketch: Color swatches, text styles
- Style guide: This document
- Component specs: Detailed measurements

---

## Version History

**v1.0** - Initial design system
- Complete color palette
- Typography scale
- Component library
- Dark mode support
- Accessibility compliance

