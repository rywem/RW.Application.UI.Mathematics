# HANDOFF — RW.Application.UI.Mathematics

The **WPF desktop** algebra calculator. The only Windows-locked project in the collection.

**Read [`Solutions/Mathematics/handoff-consumed.md`](../../Solutions/Mathematics/handoff-consumed.md) first.**

**Path:** `E:\Development\Projects\RW.Application.UI.Mathematics`
**Branch:** `feature/rw-math-workbench` (pushed to `github.com/rywem/RW.Application.UI.Mathematics`)
**Tests:** 29

---

## 1. What it is

A styled WPF calculator with three windows:

| Window | Does |
|---|---|
| `MainWindow` | Simplify · Expand · Factor · Solve · d/dx · ∫ · Evaluate, with LaTeX-rendered results and an exact-factors panel |
| `EquationPlotter` | Multi-curve function plotting (ScottPlot) |
| `LaTeXExample` | WpfMath rendering, live control + rendered bitmap |

## 2. ⚠️ Why it was broken, and the rule that came out of it

When picked up, **the app could not compile**: `MainWindow.xaml.cs` had been entirely
commented out, so every XAML event handler referenced a method that did not exist.

That is MISTAKES **M-001**. Commenting out a file to silence build errors converts a loud
failure into a silent one. Either fix the call sites or delete the file and let the compiler
enumerate the damage.

The code-behind was rewritten against the current library APIs. It works — but treat this
repo as the one with the most historical rough edges.

`Prototyping/FactorizationPrototyping.cs` is still an inherited commented-out scratch file.
Harmless; delete it if it bothers you.

## 3. Design decisions

**Factor prefers our own engine.** AngouriMath's `Factorize` leaves most quadratics
untouched, so `Factor_Click` uses `RW.Library.Mathematics` for genuine factorization and
falls back to AngouriMath only for input it cannot handle (e.g. multivariate).

**`PolynomialFormatter`** exists so factors read `(x - 2)(x - 3)` rather than
`(1x - 2)(1x - 3)` — it suppresses ±1 coefficients and emits both display and LaTeX forms.

**Styling lives in `App.xaml`** as a resource dictionary — accent palette, card borders,
templated buttons and text boxes. There is no XAML framework; it is all hand-rolled.

**The ElectricalEngineering reference was removed** (from both the csproj and the solution),
per instruction. A comment in the csproj records how to re-add it. Note that `main` in this
repo removed the same reference independently — merging the two produced the one real
conflict in this project's history.

## 4. Windows-only — and what that means

This is the **only** project in the collection that is not portable. `net9.0-windows`,
`UseWPF`, plus `WpfMath` and `ScottPlot.WPF`.

Everything else targets plain `net9.0`. For the planned iOS port, **this app is replaced, not
ported** — see `iOS.Matrix/Documentation/README.md`. The engine underneath moves across
unchanged.

## 5. Testing

29 tests: `PolynomialFormatter` units plus MainWindow-level integration exercising the
operations through the same paths the buttons use.

WPF UI itself was verified by running the app and capturing screenshots via `PrintWindow`
(which works even when the window is not foregrounded) — LaTeX rendering, plotting and the
solutions list were all confirmed visually.

## 6. Running it

```powershell
cd E:\Development\Projects\RW.Application.UI.Mathematics
dotnet build RW.Application.UI.Mathematics.sln
.\Application.UI.Mathematics\bin\Debug\net9.0-windows\RW.Application.UI.Mathematics.exe
```

## 7. If you change something here

1. This app **consumes** the modules; it should contain no mathematics. New capability goes
   in a module, then gets surfaced here.
2. Set `Console.OutputEncoding` if you add console output — results contain `∈ Ω ∫` and
   subscripts.
3. `Nullable` is **disabled** in this csproj (unlike everywhere else), so `string?`
   annotations produce warning CS8632. Either enable nullable or omit the annotations.
4. A running instance locks its DLLs; close the app before rebuilding (MISTAKES M-002).
