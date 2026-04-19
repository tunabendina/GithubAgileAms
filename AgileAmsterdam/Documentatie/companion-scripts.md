# Companion Scripts

Hier wordt elk Unity C# script uitgelegd.

---

## CompanionBehaviour.cs

Dit is het brein van de companion in Unity. Alles begint en eindigt hier.

### States

De companion heeft vier toestanden waar hij in kan zitten:

**Patrol** betekent dat hij aan het rondlopen is. Hij kiest een willekeurig punt op de NavMesh en loopt daarheen. Als hij aankomt, gaat hij even wachten en kiest dan een nieuw punt.

**Waiting** betekent dat hij stilstaat na het aankomen bij een patrolpunt. Hij kijkt dan naar de dichtstbijzijnde speler. Na een paar seconden begint hij weer te lopen.

**GoingToPlayer** betekent dat de AI heeft besloten om naar een specifieke speler toe te gaan. De companion loopt dan naar die speler toe.

**HelpingPlayer** betekent dat hij bij de speler is aangekomen en die speler aan het helpen is. Na een paar seconden gaat hij weer patrouilleren.

### Hoe beslissingen werken

Elke paar seconden (instelbaar via decisionInterval) stuurt de companion de huidige game context naar de bridge. Die context bevat informatie over alle spelers, hun scores, of ze net goed of fout hebben geantwoord, hoe ver ze van de companion af staan, en meer.

De bridge stuurt een beslissing terug met daarin wat de companion moet doen (intent), tegen wie (targetPlayerName), wat hij moet zeggen (utterance), en of hij dat nu moet uitspreken (speakNow).

Op basis van de intent reageert de companion:

**help_player** laat hem naar de speler lopen en helpen (als die speler geholpen mag worden).

**encourage_player** markeert de speler als recent benaderd (de companion hoeft er niet per se heen te lopen).

**joke** doet niks speciaals behalve de uitspraak afspelen.

**wait** doet niks.

**patrol** laat hem weer gaan patrouilleren als hij stilstond.

### Hulp regels

Een speler kan alleen geholpen worden als aan twee voorwaarden is voldaan. Ten eerste moet de cooldown voorbij zijn (standaard 12 seconden sinds de vorige keer hulp). Ten tweede moet er een minimale score achterstand zijn ten opzichte van de hoogste speler (standaard 2 punten verschil).

### Animatie en geluid

De companion heeft een Animator die reageert op de snelheid (Speed parameter). Daarnaast heeft hij voetstapgeluiden die willekeurig uit een lijst clips worden gekozen.

---

## CompanionBridge.cs (CompanionLocalBridgeClient)

Dit script is de HTTP verbinding tussen Unity en de Python bridge. Het stuurt een POST request naar het /brain endpoint met de game context als JSON, en leest het antwoord terug als een CompanionDecision object.

De base URL is standaard http://127.0.0.1:8000 en dat wijst naar de lokaal draaiende Python server.

Als er iets misgaat (netwerk fout, ongeldige JSON, lege response) dan wordt de onError callback aangeroepen met een foutmelding.

---

## CompanionVoice.cs (CompanionVoicePlayer)

Dit script regelt alle spraak van de companion.

Als er Speak() wordt aangeroepen, wordt de tekst in een wachtrij gezet. De wachtrij wordt een voor een afgewerkt. Voor elke zin stuurt het script een GET request naar het /tts endpoint van de bridge met de tekst als query parameter. De bridge stuurt een WAV bestand terug en Unity speelt dat af via de AudioSource.

Er zijn drie opties die je kan instellen:

**interruptCurrentSpeech** als dit aan staat, stopt de huidige zin en begint meteen de nieuwe.

**queueSpeechWhenBusy** als dit aan staat en de companion is al aan het praten, wordt de nieuwe zin achteraan de wachtrij gezet. Als het uit staat wordt de nieuwe zin gewoon genegeerd.

**ignoreExactDuplicateLines** als dit aan staat, wordt dezelfde zin niet twee keer achter elkaar gezegd.

---

## CompanionDecisionModels.cs

Dit bestand bevat drie dataklassen die worden gebruikt voor de communicatie tussen Unity en de bridge. Ze zijn allemaal Serializable zodat Unity ze met JsonUtility kan omzetten naar JSON en terug.

**BrainPlayerInfo** bevat alle info over een speler: naam, score, afstand, of die geholpen mag worden, of die de laagste of hoogste score heeft, en of die net goed of fout heeft geantwoord.

**BrainContextRequest** is het volledige verzoek dat naar de bridge gaat. Het bevat de huidige state van de companion, of hij aan het bewegen is, welke speler hij volgt, de trigger (waarom nu een beslissing nodig is), de persoonlijkheid en stemming, en een lijst van alle spelers.

**CompanionDecision** is het antwoord van de bridge. Het bevat de intent (wat te doen), de target speler, wat te zeggen, of het nu uitgesproken moet worden, en de reden.

---

## MockQuizPlayer.cs

Dit is een simpel test script dat een quizspeler nabootst. Elke MockQuizPlayer heeft een naam en een score. Via het context menu in Unity kan je handmatig events triggeren: goed antwoord, fout antwoord, aanmoediging nodig, of alle flags resetten.

Dit is handig om het companion systeem te testen zonder het echte quizsysteem aan te sluiten.
