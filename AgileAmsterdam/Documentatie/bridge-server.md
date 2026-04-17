# Bridge Server (bridge.py)

De bridge is een Python server gebouwd met FastAPI. Hij draait lokaal op poort 8000 en vormt de verbinding tussen Unity en de AI/TTS diensten.

---

## Configuratie

Bovenaan het bestand staan de instellingen.

**OLLAMA_URL** is het adres van de lokale Ollama server. Standaard is dat http://127.0.0.1:11434/api/generate.

**OLLAMA_MODEL** is het AI model dat gebruikt wordt. Standaard is dat qwen2.5:7b-instruct.

**WINDOWS_TTS_VOICE** kan je instellen op een specifieke Windows stem. Als je het op None laat staan, pakt hij de standaard stem van je systeem.

---

## Endpoints

### GET /

Dit is een simpele health check. Hij geeft terug dat de service draait. Handig om te controleren of de bridge aan staat.

### POST /brain

Dit is het belangrijkste endpoint. Unity stuurt hier de volledige game context naartoe als JSON. De bridge bouwt daar een prompt van en stuurt die naar Ollama.

Het proces gaat zo: de bridge ontvangt de context, bouwt een gedetailleerde prompt met instructies voor het AI model, stuurt dat naar Ollama, en wacht op het antwoord. Het antwoord is JSON met daarin de intent (wat te doen), de target speler, de uitspraak, of het nu gesproken moet worden, en de reden.

De bridge doet ook validatie op het antwoord. Als de intent niet geldig is, wordt het "wait". Als de target speler niet bestaat in de spelerslijst, wordt het leeggemaakt. Als het intent "help_player" is maar er geen geldige speler bij zit, wordt het ook "wait".

Als er iets misgaat (Ollama reageert niet, ongeldige JSON, timeout) dan geeft de bridge een veilige fallback terug met intent "wait" en een lege uitspraak. Het spel gaat dus altijd door, ook als de AI even niet werkt.

### GET /tts?text=...

Dit endpoint maakt spraak van tekst. Unity stuurt de tekst als query parameter en krijgt een WAV audiobestand terug.

De bridge normaliseert eerst de tekst: rare unicode tekens worden vervangen, slimme aanhalingstekens worden gewone aanhalingstekens, en de tekst wordt beperkt tot 300 tekens.

Dan draait de bridge een PowerShell script dat de System.Speech.Synthesis module van Windows gebruikt om de tekst om te zetten naar een WAV bestand. Dat bestand wordt teruggestuurd als audio/wav response.

Het tijdelijke WAV bestand wordt na het versturen opgeruimd.

### GET /voices

Dit endpoint geeft een lijst van alle beschikbare Windows stemmen terug. Handig om te kijken welke stemmen er op je systeem staan als je WINDOWS_TTS_VOICE wilt instellen.

---

## De prompt

De prompt die naar Ollama gaat is heel specifiek. Hij vertelt het model dat het een quiz companion is met een bepaalde persoonlijkheid. Hij moet exact het juiste JSON schema teruggeven. Er zitten gedragsregels in zoals: praat met alle spelers, niet alleen de slechtste; plaag soms de beste speler; reageer op foute antwoorden; hou het kort en puntig; verzin geen spelers die niet bestaan.

De volledige game context wordt ook meegestuurd: alle spelers met hun scores, afstanden, flags, en de huidige state van de companion.
