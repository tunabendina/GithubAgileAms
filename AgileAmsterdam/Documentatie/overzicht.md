# Overzicht

## Wat doet dit systeem?

Het AI Companion systeem is een slim NPC karakter in een Unity quizgame. De companion loopt rond in de spelwereld, kijkt naar wat spelers aan het doen zijn, en beslist zelf wanneer hij iets moet zeggen of doen. Hij kan spelers aanmoedigen, plagen, helpen, of gewoon een grap maken.

## Hoe werkt het in het kort?

Het systeem bestaat uit twee grote stukken: de Unity kant en de Python bridge.

In Unity draait de companion als een GameObject met een NavMeshAgent. Dat betekent dat hij zelf over de kaart kan lopen. Elke paar seconden kijkt hij naar de huidige situatie in het spel (wie heeft welke score, wie heeft net goed of fout geantwoord) en stuurt die informatie naar de bridge.

De bridge is een kleine Python server die lokaal draait op je computer. Die server pakt de spelinformatie, stuurt het naar een lokaal AI model (Ollama met Qwen), en krijgt daar een beslissing terug. Bijvoorbeeld: "ga naar speler Alice en moedig haar aan" of "maak een grap tegen Bob". Die beslissing gaat terug naar Unity.

Als de beslissing ook spraak bevat, stuurt Unity de tekst naar het TTS (text to speech) endpoint van de bridge. De bridge maakt er dan een WAV audiobestand van met Windows spraaksynthese, en Unity speelt dat af.

## De onderdelen op een rij

**CompanionBehaviour** is het hoofdscript. Dit regelt de states (patrouilleren, wachten, naar speler lopen, speler helpen), de beweging, en het aanvragen van beslissingen bij de bridge.

**CompanionBridge** (CompanionLocalBridgeClient) is de HTTP client in Unity. Die stuurt JSON naar de bridge en leest het antwoord terug.

**CompanionVoice** (CompanionVoicePlayer) regelt het afspelen van spraak. Hij haalt WAV audio op van de bridge en speelt het af via een AudioSource. Hij heeft een wachtrij zodat zinnen niet door elkaar heen praten.

**CompanionDecisionModels** bevat de dataklassen die Unity en de bridge gebruiken om met elkaar te praten. Dingen als spelerinfo, de context van het spel, en de beslissing van de AI.

**MockQuizPlayer** is een test/mock script dat een speler nabootst. Handig om te testen zonder het echte quizsysteem.

**bridge.py** is de Python server. Die heeft drie endpoints: een voor AI beslissingen (/brain), een voor spraak (/tts), en een om beschikbare stemmen op te vragen (/voices).
