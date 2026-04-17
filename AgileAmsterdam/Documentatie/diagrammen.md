# Diagrammen

Alle diagrammen zijn geschreven in Mermaid syntax. Je kan ze bekijken in elke Markdown viewer die Mermaid ondersteunt, zoals GitHub, VS Code met Mermaid extensie, of mermaid.live.

---

## 1. State Machine — Companion Gedrag

Dit diagram laat zien in welke toestanden de companion kan zitten en hoe hij van de ene naar de andere gaat.

De companion begint altijd in `Patrol`. Als hij aankomt bij zijn punt gaat hij even naar `Waiting`. Vanuit `Waiting` gaat hij weer naar `Patrol` tenzij de AI beslist om naar een speler te gaan. Dan gaat hij naar `GoingToPlayer` en als hij aankomt bij de speler naar `HelpingPlayer`. Na het helpen gaat hij altijd terug naar `Patrol`.

```mermaid
flowchart LR
    subgraph Unity
        CB[CompanionBehaviour]
        BC[BridgeClient]
        VP[VoicePlayer]
        MP[MockQuizPlayers]
    end

    subgraph PythonBridge
        BR[FastAPI Server op poort 8000]
        BRAIN[brain endpoint]
        TTSE[tts endpoint]
    end

    subgraph ExterneDiensten
        OL[Ollama op poort 11434]
        WS[Windows Speech API]
    end

    CB --> MP
    CB --> BC
    CB --> VP
    BC -->|POST brain| BRAIN
    VP -->|GET tts| TTSE
    BRAIN -->|generate| OL
    TTSE -->|PowerShell| WS