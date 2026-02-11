# Bombaberti: Cellular Automata Research Framework

This repository contains the practical implementation, nicknamed **"Bombaberti"**, developed for my **Bachelor's Thesis in Computer Science** at the University of Wuppertal. The project explores the intersection of mathematical simulation and procedural generation in game design.

## Project Vision: "What if Terraria used Cellular Automata?"
The goal was to move beyond static grid simulations and explore how a dynamic, destructible environment *could look like* if it were driven by CA logic. 

Instead of using traditional procedural noise or manual tile-placement, this project investigates using various Cellular Automata models to generate organic-looking terrain and structures. The focus was on testing how these mathematical rulesets behave and interact when forced into a 2D game loop with real-time player interaction.

## Key Technical Features
* **Creative Interaction Logic:** I implemented a unique way for CAs to interact with classic game mechanics. For example, in a "Bomberman-style" context, explosions aren't just static damage zones; they act as triggers that cause the surrounding CA-grid to re-iterate or mutate, creating a dynamic, evolving environment.
* **Rapid Platform Adoption (Java to C#):** This was my first major project using **C# and Unity**. I independently learned the framework and language within a very short timeframe to meet the technical requirements of my thesis.
* **Modular Architecture:** I developed a sandbox system where different CA rulesets can be swapped and variables manipulated on the fly to observe generation outcomes in real-time.

## Implemented Models & Research Focus
A core part of the research was documenting the "translation" of pure mathematics into a functional game engine. Note that these implementations prioritize **game-logic behavior** over 1:1 scientific replication:

* **Elementary Cellular Automata (ECA):** Adapted for a 2D environment to observe vertical and horizontal growth patterns (as opposed to classical 1D pyramid generation).
* **Conway’s Game of Life:** Used to simulate emergent "organic" erosion or growth patterns within the destructible environment.
* **Lenia (Continuous CA):** Experimented with smooth, life-like movement patterns to study more fluid environmental changes.

## Repository Status & Disclaimer
* **Non-Official Repository:** Please note that this GitHub repository is **not an official part of the submitted thesis document**. It serves as a personal collection of the scripts and logic developed during the research phase.
* **Theoretical Reflection:** The official thesis focuses on the scientific analysis and mathematical evaluation of these systems, including an analysis of why certain models behave differently when moved from pure mathematics into a game engine.
* **Research Prototype:** This is a proof-of-concept. The focus lies on the underlying procedural logic rather than a polished final game product.

## Tech Stack
* **Language:** C#
* **Engine:** Unity
* **Focus:** Procedural Content Generation (PCG), Mathematical Simulation
