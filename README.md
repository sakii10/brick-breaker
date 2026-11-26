# 3D Brick Breaker

A 3D take on the classic Brick Breaker arcade game, built with Unity. Move the paddle with your mouse, bounce the ball into colorful blocks, break them all, and clear three levels, the last one with automatically generated blocks.

## Gameplay Video

https://github.com/user-attachments/assets/918df37e-4923-4a94-94d0-72193c2de567

## Game Overview

A ball bounces around a walled arena. You control a slider (the paddle) at the bottom with the mouse and keep the ball in play. Every block has a number of hit points shown by its color, so tougher blocks take several hits. Knock out every block to move to the next level, and don't let the ball fall off the arena or the level restarts.

## Features

- **Mouse-controlled paddle** – Smooth left and right movement that follows the cursor
- **Realistic ball bounce** – Frictionless physics material so the ball keeps bouncing forever
- **Angle-based paddle bounces** – The ball direction depends on where it hits the paddle
- **Blocks with health** – Blocks change color as they take damage and disappear at zero health
- **Three levels** – Each level has its own layout, and levels load one after another
- **Generated blocks** – In the last level the blocks are created by code in a grid
- **Live HUD** – Shows the current level and the number of blocks left
- **Win screen** – A congratulation message with a countdown before the game restarts
- **Restart on fall** – If the ball falls, the level starts again
- **Skybox and lighting** – Custom skybox and lights for a better look

## Controls

| Input                      | Action              |
|----------------------------|---------------------|
| Move the mouse left/right  | Move the paddle     |
