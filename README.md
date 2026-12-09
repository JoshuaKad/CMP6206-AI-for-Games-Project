# AI For Games Project

## Description/overview
This project will be a sci-fi shooter with different enemy raids that the player has to get past. The difficulty will increase as you go through the different raids and different enemies will have different abilities. The game will be made in Unity.

### AI Features To Include:
- [x] • Finite state machine - Through implementing enemies that follows and attacks the player. Different states like idle, wander, chase etc
 
- [x] • Agent sensors - Enemies will sense when a player is nearby. Different senses like sight, hearing through footsteps, gunshots etc

- [ ] • Pathfinding - Enemies will have the ability to move around the map and around objects to reach the player using A* pathfinding. Findind the most efficient method to reach the player

- [ ] • Behaviour trees - To control the animation for the between the different states

- [ ] • Goal oriented action planning - To enable enemies to follow actions to gain a specific goal

- [ ] • Steering behaviours and boids - For smooth movement with enemies

## Current progress
Created Github repository

Created project scene

Implemented finite state machines with 2 current functional states: Idle and chase

Completed sensors implementation, Sensors work by sensing if a player is withing the sight of the agent

Started A* pathfinding implementation

Added player movement

Added Camera movement

## Research
### Finite state machines
• Finite state machines are used to manage complex behaviours in game development

• Different states, transitions and actions

• Managing AI states like patrolling, chasing, and attacking. 

### Sensors
• Agents have sensors or mechanisms to observe and perceive aspects of their environment

• Sensors are tools that AI agent uses to perceive their environment

• Sensors can be sight, hearing, smell, sound etc

## Tutor Feedback
The feedback from the tutor has stated about possible issues when implementing behaviour trees specifically within unity. I will work on this by attempting to implement behaviour trees within my project and troubleshooting any issues that may be faced.

## Methodology/planning
Will be using Github project boards to implement the use of KANBAN for the project planning.

## References
https://medium.com/@parameesupipiinduwari/finite-state-machines-in-game-development-3c12dc4d667a

https://medium.com/@eveciana21/new-input-system-smooth-movement-7ad38e81fb1b

https://www.youtube.com/watch?v=znZXmmyBF-o

https://www.geeksforgeeks.org/artificial-intelligence/intelligent-agent-in-ai/