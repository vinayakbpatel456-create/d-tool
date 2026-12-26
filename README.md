# D-Tool · Diamond Tool

**▶ Try it live: https://vinayakbpatel456-create.github.io/d-tool/**

**Tool 1 of 20 · Version 1.0.** I'm building 20 tools that help everyday people understand what they're buying, avoid being misled, and solve real problems in their lives.

D-Tool lets anyone see a realistic diamond before buying one for a ring, earrings or a necklace, and **try the ring on their own hand with their phone camera**. Change the shape, carat, colour and clarity and the stone changes in front of you, so the jeweller's grading terms finally make sense.

## The problem

Buying a diamond is one of the largest purchases most people make, and the language is designed for experts: "G colour", "VS1", "feather inclusion". Customers can't picture what those grades mean, so they can't tell whether paying more for a higher grade is worth it. That gap is where people get oversold.

## What it does

- **A realistic diamond, ray traced with real diamond optics.** Light enters the stone, bends (refractive index 2.42), bounces off the facets inside and splits into rainbow "fire" (dispersion 0.044), just like a real stone under jeweller's lights. The cut is a 57-facet round brilliant with ideal proportions (56% table, 34.5° crown, 40.75° pavilion).
- **Try it on your hand.** Tap *Try it on your hand*, allow the camera, and hold your hand under the phone with the back of your hand towards it. Hand tracking (Google MediaPipe) finds your ring finger; D-Tool then measures the finger's width from the picture and follows the skin itself from frame to frame, so the ring fits and stays put. It sits at real scale, follows your hand, and the back of the band hides behind your finger. *Take photo* saves or shares the picture. The camera image never leaves your phone.
- **Real millimetre scale.** The stone, prongs and band are modelled in real sizes (a 1 ct round is about 6.5 mm on a size-7 band), so what you see on your finger is what you'd get.
- **Big diamond in the centre.** Drag or scroll to turn it, pinch to zoom, and switch between top and side views.
- **Two arrows to change the shape:** Round, Cushion, Princess, Asscher, Heart, Pear, Radiant, Emerald, Oval and Marquise (the arrow keys work too). Emerald and Asscher are true **step cuts**, with long parallel facets that give the "hall of mirrors" look, not a stretched brilliant. Elongated brilliants even show the darker "bow-tie" real ovals and marquises have.
- **Set the way a ring setter does it:** long shapes stand across the band and point along the finger, sharp tips get V-shaped claws, and the basket follows each stone's own outline.
- **Ten setting types:** basket, cocktail, peg, shank, halo, hidden halo, bezel, half bezel, bar and solid base, each with a plain line on what it is good for. Halos use small ray-traced diamonds.
- **Four prong shapes:** round, claw, petite claw and tab.
- **Price guide:** a price range for the natural diamond alone, and what one step down in weight, colour or clarity would save. It is fitted to about 186,000 listings published on Kaggle in March 2023 (dataset by hrokr, CDLA-Permissive 1.0). On listings it had not seen, the typical miss was 7% and 80% fell inside the range. Prices have changed since: use it to compare, not as a quote. Built by `tools/prices.cs`.
- **Carat:** a slider that shows the stone's approximate size in millimetres.
- **Colour, D to M, plus fancy colours:** body colour builds up along the light's path inside the stone, so lower grades and bigger stones look warmer, as in real life. Fancy yellow, pink, blue, green and champagne are included.
- **Clarity, FL to I1:** FL and IF are clean; from VVS down, inclusions appear and grow in number and size. They sit *inside* the crystal and are found by the ray tracer, so you see them through the facets. They are drawn to scale at sizes typical of each grade, so VVS and VS stones look clean until you look closely. Graders also weigh number, place and contrast, so every real stone differs.
- **Inclusion types:** feathers are hair-thin cracks, crystals are tiny faceted grains with a dark outline, clouds are clusters of specks, needles are fine lines and pinpoints are single dots.
- **10x loupe:** fills the view with the stone, face up, and labels each kind of inclusion with its size, the way a jeweller would point them out.
- **Wear it as:** loose, ring, pendant or earrings, in platinum, yellow gold or rose gold.
- **Copy my diamond:** a one-line summary a customer can send to a jeweller to compare like for like.

## Three angles

- **Marketing:** turns technical grades into something a customer can see and feel, and builds trust by explaining instead of selling.
- **IT:** real-time ray tracing in the browser (three.js, with a custom facet tracer) and on-device hand tracking (MediaPipe). It's one HTML file with no build step and no server. Nothing is uploaded or collected; choices are saved only in the visitor's own browser, and quality adapts automatically on slower phones.
- **What's unique:** most diamond sites show a photo of one stone. D-Tool shows what each grade *changes* on a physically accurate stone you control, then puts it on your own hand.

## Run it

Open `index.html` in a browser. It needs an internet connection to load three.js and the fonts.

To serve it locally on Windows without installing anything:

```powershell
powershell -ExecutionPolicy Bypass -File tools/serve.ps1 -Port 5520
```

Then open http://localhost:5520.

## Notes

- Sizes are typical for well-cut stones. Real stones vary with cut proportions.
- Natural and lab-grown diamonds look identical, to the eye and in this tool. Only a lab report (IGI, GIA) tells them apart, so always ask for the report and check that its number matches the laser inscription on the stone's girdle.
- Try-on needs a phone or laptop camera and an https page (the live link is). The ring size shown is a guide, not a fitting.
- Every facet is one exact flat plane. Round, cushion, heart, pear, oval and marquise use brilliant plans; princess and radiant have chevron pavilions; emerald and asscher are step cuts. Real stones vary from cutter to cutter.
- The price guide uses real listings, never made-up numbers. The dataset does not say whether its stones are natural; their price level matches natural stones, not lab-grown ones.
