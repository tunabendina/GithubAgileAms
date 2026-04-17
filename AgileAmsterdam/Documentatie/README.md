# AI Companion Systeem — Documentatie

Dit is de documentatie voor het AI Companion systeem in het Agile Amsterdam Unity project. De companion is een slim NPC karakter dat rondloopt in de quizwereld, spelers in de gaten houdt, en op het juiste moment reageert met spraak en acties.

Alles staat uitgelegd in simpel Nederlands zodat iedereen het kan begrijpen. De documentatie is opgesplitst in losse bestanden zodat je snel kan vinden wat je zoekt.

## Bestanden

[Overzicht](overzicht.md) geeft een korte samenvatting van wat het systeem doet en hoe alle onderdelen samenwerken.

[Companion Scripts](companion-scripts.md) legt elk Unity C# script uit en wat het precies doet.

[Bridge Server](bridge-server.md) legt de Python FastAPI bridge uit die Ollama en TTS aan Unity koppelt.

[Datamodellen](datamodellen.md) beschrijft alle datastructuren die heen en weer gestuurd worden tussen Unity en de bridge.

[Diagrammen](diagrammen.md) bevat alle visuele diagrammen: de state machine, class diagram, sequence diagram, en de volledige flow van een beslissing.
