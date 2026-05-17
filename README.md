# StoryEngine - Motor de poveste interactivă

Proiect realizat în C# / Windows Forms pentru materia POO/PCLP3.

## Descriere
Sistem pentru povești interactive bazate pe blocuri narative conectate ca un graf orientat.

## Structura proiectului
- **Story.Model** – Clasele de date (StoryBlock, DecisionDefinition, etc.)
- **Story.Engine** – Logica de joc (GameEngine, GameState)
- **Story.Persistence** – Serializare JSON și arhive ZIP
- **Story.Player** – Aplicația de citire/rulare a poveștii
- **Story.Editor** – Aplicația de editare a poveștii

## Tehnologii
- C# / .NET 10
- Windows Forms
- System.Text.Json
- System.IO.Compression

## Cum rulezi
1. Deschide `StoryEngine.sln` în Visual Studio
2. Setează `Story.Editor` ca Startup Project pentru a crea povești
3. Setează `Story.Player` ca Startup Project pentru a rula povești
