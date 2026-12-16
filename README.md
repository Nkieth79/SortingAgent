\# SortingAgent - Unity ML-Agents



Reinforcement learning agent built in Unity 2022.3.62f2 using ML-Agents and C#.



\## Preview

!\[Preview](images/preview.png)



\## Gameplay

!\[Gameplay](images/gameplay.png)



\## What It Does

\- Agent pushes red objects into the left bin and blue/green objects into the right bin.

\- Trained using Unity ML-Agents.

\- Tested in Inference Only mode using `Assets/Models/SUBMISSION.onnx`.



\## Project Structure

\- `Assets/Scripts/SortingAgent.cs` - Agent logic and rewards

\- `Assets/Scenes/SampleScene.unity` - Main scene

\- `Assets/Models/SUBMISSION.onnx` - Trained brain

\- `Assets/Models/SortingAgent.onnx` - Backup brain



\## How to Run

1\. Open project in Unity 2022.3.62f2

2\. Open `Assets/Scenes/SampleScene.unity`

3\. Select `Agent`, set Behavior Type to `Inference Only`

4\. Press Play

