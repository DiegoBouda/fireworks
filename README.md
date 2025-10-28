# Fireworks

A 2D fireworks simulation built with C# and MonoGame.

## Description

Interactive fireworks simulator where you can launch and watch colorful fireworks explode with realistic physics. Particles are affected by gravity and follow explosion patterns.

## Features

- Launch fireworks with random colors and trajectories
- Realistic particle physics with gravity
- Explosion patterns that create 60-100 particles per firework
- Interactive particle creation with mouse clicks
- Visual shapes and particle rendering

## Requirements

- .NET 8.0 SDK
- MonoGame 3.8

## How to Run

1. Navigate to the `FireworksSimulator` directory:
   ```bash
   cd FireworksSimulator
   ```

2. Build and run the project:
   ```bash
   dotnet run
   ```

## Controls

- **Spacebar**: Launch a random firework
- **Left Click**: Create a particle at cursor position
- **Right Click**: Place a rectangle at cursor position
- **Middle Click**: Clear all shapes
- **ESC**: Exit the application

## Project Structure

- `FireworksSimulator/` - Main game application
- `Fireworks/` - Core firework and particle logic
- `DrawingLibrary/` - Graphics and input abstraction
- `ShapeLibrary/` - Shape definitions (circles, rectangles, vectors)
- `FireworksTests/` - Unit tests

## Running Tests

```bash
dotnet test
```
