# D-Tool · Diamond Tool

**▶ Try it live: https://vinayakbpatel456-create.github.io/d-tool/**

**Tool 1 of 20.** I'm building 20 tools that help everyday people understand what they're buying, avoid being misled, and solve real problems in their lives.

D-Tool lets anyone build a diamond on screen before buying one for a ring, earrings or a necklace. You change the shape, carat, colour and clarity and watch a big 3D diamond change in front of you, so the jeweller's grading terms finally make sense.

## The problem

Buying a diamond is one of the largest purchases most people make, and the language is designed for experts: "G colour", "VS1", "feather inclusion". Customers can't picture what those grades mean, so they can't tell whether paying more for a higher grade is worth it. That gap is where people get oversold.

## What it does

- **A big 3D diamond in the centre.** Drag or scroll to turn it, pinch to zoom, and switch between top and side views.
- **Two arrows to change the shape:** Round, Princess, Oval, Emerald, Cushion, Pear, Heart and Marquise (the arrow keys work too).
- **Carat:** a slider that shows the stone's approximate size in millimetres.
- **Colour, D to M:** the stone warms as you go down the scale, with a plain-English note for each grade.
- **Clarity, FL to I1:** lower grades show more inclusions inside the stone.
- **Inclusion type:** pinpoint, crystal, feather, cloud or needle, each drawn its own way. They're shown larger than life so the difference between grades is visible.
- **Wear it as:** loose, ring, pendant or earrings, in platinum, yellow gold or rose gold.
- **Copy my diamond:** a one-line summary a customer can send to a jeweller to compare like for like.

## Three angles

- **Marketing:** turns technical grades into something a customer can see and feel, and builds trust by explaining instead of selling.
- **IT:** real-time 3D in the browser with three.js. It's one HTML file with no build step, no server, and no data collected; choices are saved only in the visitor's own browser.
- **What's unique:** most diamond sites show a photo of one stone. D-Tool shows what each grade *changes*, side by side, on a stone you control.

## Run it

Open `index.html` in a browser. It needs an internet connection to load three.js and the fonts.

To serve it locally on Windows without installing anything:

```powershell
powershell -ExecutionPolicy Bypass -File tools/serve.ps1 -Port 5520
```

Then open http://localhost:5520.

## Notes

- Sizes are typical for well-cut stones. Real stones vary with cut proportions.
- Prices are deliberately not shown. Any price guide will use real market data, not made-up numbers.
