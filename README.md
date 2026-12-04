# AI BOXING 2D

A 2D ragdoll boxer that learns to walk towards an enemy and hit him, trained with a neural network and a genetic algorithm.

## Features

- Scalable neural network written from scratch, with adjustable settings in the game

- Live network visualization

- Saving system

- Physics-based ragdoll with 13 body parts


## How it works

- The network has 34 inputs: 2 for each body part, plus others like head height, torso angle, time, distance to the target, etc.

- After each run, the best agent becomes the parent for the next generation, where new agents get the same weights with random mutations.

- The best agent is decided by the reward it gets. The reward comes from the distance covered, hits, etc.

## Settings

- All reward values can be changed on the Boxer prefab.