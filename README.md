# Heldentocht

*Nederlands · [English below](#english)*

Een tekstavontuur in de console, gebouwd in C#. Je stelt een party van helden samen, kiest je route vanuit het dorp, trekt door landhuizen, moerassen en grotten vol monsters en geheimen, stelt vragen aan het Orakel en neemt het uiteindelijk op tegen een eindbaas.

Ik bouw dit project om C# te leren. Het is begonnen als een simpele dobbelsteen-app en groeit stap voor stap uit tot een echt spel. Het idee is gebaseerd op *Heldentocht*, een D&D-achtig dobbelspel dat ik eerder op papier heb gemaakt.

## Waar ik naartoe wil

### Je party

Je begint met het samenstellen van je party: maximaal vier helden, elk met een eigen naam en rol. Een **krijger** kan veel hebben en houdt de monsters bij de rest vandaan. Een **dief** is snel, vindt wat anderen missen en slaat toe als een monster even niet oplet. Een **magiër** is kwetsbaar, maar vanaf een veilige plek heel gevaarlijk. Een **genezer** houdt iedereen op de been. Elke rol heeft eigen stats en is ergens goed in, en daardoor speelt elke party anders.

### Op pad

Elk avontuur begint in het dorp. Daar kies je welke kant je op gaat: het bospad, de weg naar het oude landhuis, het pad langs het moeras. Welke routes je krijgt, verschilt per keer, dus geen enkele run is hetzelfde.

Elke plek heeft zijn eigen sfeer en zijn eigen bewoners. In het landhuis spoken ondoden rond, in het moeras hebben goblins zich verschanst, en in de grotten wachten spinnen. Een locatie bestaat uit kamers die elke keer anders worden uitgekozen: de bibliotheek, de eetzaal, de kelder...

### Kamers die je moet lezen

Als je een kamer binnenkomt, krijg je een beschrijving, en daarin zit alles wat je kunt doen. Je hoort botten rammelen tussen de boekenkasten. Je ziet dat één kast net iets scheef staat. Bij het raam ligt een omgevallen tafel waar je achter zou kunnen schuilen. Wie goed leest, heeft een voordeel.

### Het Orakel

Twijfel je? Dan vraag je het het Orakel. Veel vragen horen bij wat je in de kamer ziet: *"Kan ik de boekenkast verschuiven?"*, *"Kan ik de kroonluchter laten vallen?"*. Het antwoord hangt af van een dobbelsteen en van wie het probeert: een krijger verschuift die kast makkelijker dan een magiër.

Maar elke poging kost je beurt. Lukt het, dan heb je misschien net een geheime doorgang gevonden, en het spel onthoudt dat die open is. Mislukt het, dan staat het monster al naast je. Je kunt het Orakel ook iets vrijs vragen, en dan beslist de dobbelsteen: *nee*, *ja, maar...* of *ja*.

### Slim vechten

Een gevecht is meer dan slaan. Je kunt dekking zoeken, maar dan kun je alleen nog op afstand aanvallen en is er niet voor iedereen plek. Je kunt je zwaard gooien, maar dan sta je daarna met lege handen. Elke keuze heeft een voordeel en een prijs.

### Het einde

Aan het eind van je route wacht de eindbaas. Versla hem en je verhaal is voltooid.

## Voortgang

Project gestart op **01-12-2026**.

**Fase 0: de basis**
- [x] Dobbelsteen-app: kies d3 t/m d20, kies het aantal en gooi opnieuw met Enter
- [x] Code opgesplitst in classes: `Dobbelsteen`, `Held`, `Monster`
- [x] Gevecht held tegen monster: d20 tegen verdediging om te raken, schade met de wapen-dobbelsteen
- [x] `Verteller`: berichten met korte pauzes voor meer spanning
- [x] `Wezen` als basis-class: held en monster delen HP, schade en aanvallen
- [x] `MonsterGenerator`: willekeurig monster per gevecht
- [x] Gevechtsketen: monsters achter elkaar, rust tussendoor en een score

**Fase 1: een avontuur met begin en eind**
- [x] Intro waarin je je held een naam geeft
- [x] Monsters met een eigen introtekst
- [x] Eindbaas na een vast aantal gevechten, met een overwinningsscherm
- [x] Kritieke treffers (natuurlijke 20) en missers (natuurlijke 1)
- [x] Healing potions

**Fase 2: een betere basis**
- [ ] `Spel`-class die de flow van het spel regelt
- [ ] Menu per beurt (aanvallen, Orakel, drankje)
- [ ] Monsters en hun stats inladen uit JSON

**Fase 3: de party**
- [ ] Rollen met eigen stats: krijger, dief, magiër, genezer
- [ ] Checks: d20 plus bonus tegen een moeilijkheid (8 makkelijk, 12 normaal, 15 moeilijk)
- [ ] Party van maximaal 4 helden
- [ ] Gevechten tegen meerdere monsters, met beurtvolgorde en het kiezen van een doelwit
- [ ] Speciale acties per rol (bijvoorbeeld het Schild van de magiër)

**Fase 4: de wereld**
- [ ] Begindorp met een routekeuze die per run verschilt
- [ ] Locaties met eigen monsterfamilies (landhuis, moeras, grotten, bos)
- [ ] Kamers die per run willekeurig uit een locatie gekozen worden, ingeladen uit JSON
- [ ] Verhaalbeschrijvingen die zichzelf opbouwen, met hints over monsters en objecten
- [ ] Objecten in kamers met eigen vragen voor het Orakel en een check
- [ ] Het spel onthoudt wat er veranderd is (een deur die open is)
- [ ] Dekking zoeken: +3 verdediging, alleen aanvallen op afstand, beperkte plekken
- [ ] Vrije ja/nee-vragen aan het Orakel

**Later misschien**
- [ ] De party opsplitsen (een held die tijdens het gevecht een geheime doorgang in gaat)
- [ ] Je wapen gooien en weer oprapen
- [ ] Meerdere eindbazen en verhalen
- [ ] XP en levels
- [ ] Opslaan en verder spelen

## Zelf spelen

Je hebt de [.NET SDK](https://dotnet.microsoft.com/download) nodig (versie 11).

```
git clone https://github.com/max548-dev/heldentocht.git
cd heldentocht
dotnet run
```

---

<a id="english"></a>

# Heldentocht (English)

A text adventure for the console, built in C#. You put together a party of heroes, choose your route from the village, travel through mansions, swamps and caves full of monsters and secrets, ask the Oracle for guidance and finally face the end boss.

I'm building this project to learn C#. It started as a simple dice app and is growing step by step into a real game. The idea is based on *Heldentocht* ("Hero's Journey"), a D&D-style dice game I designed on paper earlier.

## Where this is going

### Your party

You start by building your party: up to four heroes, each with their own name and role. A **warrior** can take a beating and keeps the monsters away from the others. A **rogue** is quick, finds what others miss and strikes when a monster isn't paying attention. A **mage** is fragile, but very dangerous from a safe spot. A **healer** keeps everyone on their feet. Every role has its own stats and strengths, so every party plays differently.

### Setting out

Every adventure starts in the village. There you choose which way to go: the forest path, the road to the old mansion, the trail along the swamp. The routes you're offered change every time, so no two runs are the same.

Every place has its own atmosphere and its own inhabitants. Undead haunt the mansion, goblins have dug in at the swamp, and spiders lie in wait in the caves. A location is made up of rooms that are picked differently each time: the library, the dining hall, the cellar...

### Rooms you need to read

When you enter a room, you get a description, and everything you can do is hidden in it. You hear bones rattling between the bookcases. You notice one shelf is standing slightly crooked. By the window lies an overturned table you could hide behind. Careful readers have the advantage.

### The Oracle

Not sure what to do? Ask the Oracle. Many questions come from what you see in the room: *"Can I move the bookcase?"*, *"Can I drop the chandelier?"*. The answer depends on a die roll and on who's trying: a warrior moves that bookcase more easily than a mage.

But every attempt costs your turn. Succeed, and you might have just found a secret passage, and the game remembers it's open. Fail, and the monster is already next to you. You can also ask the Oracle anything you like, and the dice decide: *no*, *yes, but...* or *yes*.

### Fighting smart

A fight is more than swinging a sword. You can take cover, but then you can only attack from range, and there isn't room for everyone. You can throw your sword, but then you're empty-handed. Every choice has an upside and a cost.

### The end

At the end of your route, the boss awaits. Defeat it and your story is complete.

## Progress

Project started on **01-12-2026**.

**Phase 0: the basics**
- [x] Dice app: pick d3 to d20, choose how many and roll again with Enter
- [x] Code split into classes: `Dobbelsteen` (dice), `Held` (hero), `Monster`
- [x] Hero vs. monster combat: d20 against defense to hit, damage with the weapon die
- [x] `Verteller` (narrator): messages with short pauses for more tension
- [x] `Wezen` (creature) base class: hero and monster share HP, damage and attacks
- [x] `MonsterGenerator`: a random monster for every fight
- [x] Fight chain: monsters one after another, rest in between and a score

**Phase 1: an adventure with a beginning and an end**
- [x] Intro where you name your hero
- [x] Monsters with their own intro text
- [x] End boss after a set number of fights, with a victory screen
- [x] Critical hits (natural 20) and misses (natural 1)
- [x] Healing potions

**Phase 2: a better foundation**
- [ ] `Spel` (game) class that handles the game flow
- [ ] Menu per turn (attack, Oracle, potion)
- [ ] Load monsters and their stats from JSON

**Phase 3: the party**
- [ ] Roles with their own stats: warrior, rogue, mage, healer
- [ ] Checks: d20 plus bonus against a difficulty (8 easy, 12 normal, 15 hard)
- [ ] Party of up to 4 heroes
- [ ] Fights against multiple monsters, with turn order and target selection
- [ ] Special actions per role (for example the mage's Shield)

**Phase 4: the world**
- [ ] Starting village with a route choice that changes every run
- [ ] Locations with their own monster families (mansion, swamp, caves, forest)
- [ ] Rooms picked at random from a location each run, loaded from JSON
- [ ] Room descriptions that build themselves, with hints about monsters and objects
- [ ] Objects in rooms with their own Oracle questions and a check
- [ ] The game remembers what changed (a door that's open)
- [ ] Taking cover: +3 defense, ranged attacks only, limited spots
- [ ] Free yes/no questions for the Oracle

**Maybe later**
- [ ] Splitting the party (a hero slipping into a secret passage mid-fight)
- [ ] Throwing your weapon and picking it back up
- [ ] Multiple bosses and stories
- [ ] XP and levels
- [ ] Save and continue

## Play it yourself

You'll need the [.NET SDK](https://dotnet.microsoft.com/download) (version 11).

```
git clone https://github.com/max548-dev/heldentocht.git
cd heldentocht
dotnet run
```

*The game itself is in Dutch.*