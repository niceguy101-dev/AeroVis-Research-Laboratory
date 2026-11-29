# AeroVis Research Laboratory

**Exploratory browser graphics · Three.js · Fictional civilian spacecraft**

A small interactive 3D gallery presenting three **fictional civilian spacecraft**. This early prototype is an exercise in browser-based 3D scenes, object construction, camera controls, and animation—not a validated flight simulator or a model of real spacecraft performance.

## What you can explore

- Three selectable fictional exhibits: **Aurora** passenger shuttle, **Celeste** orbital habitat, and **Horizon** solar explorer.
- Orbit, rear, and side camera views.
- Pause, resume, or scrub the exhibit rotation.
- Responsive WebGL rendering using Three.js.

## Run locally

1. Download or clone this repository.
2. From its folder run `python3 -m http.server 8000`.
3. Open `http://localhost:8000` in a browser with WebGL support and internet access to jsDelivr.

The application is in [`index.html`](index.html). See [`RUNNING.md`](RUNNING.md) for short usage instructions.

## Scope and limitations

The models, shapes, and motion are **artistic and fictional**. The prototype contains no physical flight dynamics, predictive telemetry, guidance, targeting, or real vehicle specifications. Its browser operation has **not been independently verified** in this review.

## Project status

**Early-stage graphics demonstration (version 0.1).** This project records an exploration of 3D visualisation rather than a finished research claim.
