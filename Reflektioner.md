# Övning 4 – Smarta hemmet

## Mina reflektioner

Lägg `Reflektioner.md` i roten av ditt Git-repo och fyll i filen medan du arbetar. Skriv kort med egna ord. Använd gärna ett exempel från din kod.

- Ersätt _Mitt svar_ med din text. I tabellerna fyller du i de tomma rutorna.
- Vid ett experiment skriver du din gissning innan du testar. Behåll gissningen även om resultatet blev ett annat.
- Har du redan svarat i en kodkommentar? Hänvisa till fil och metod här så räcker det.
- Gör del 1–10, del 15 och de avslutande frågorna. Del 11–14 är frivilliga.

## Del 1 – Bygg problemet först

**Vad är skillnaden mellan `device is Washer` och `(Washer)device`?** Vad händer om du försöker casta ett kylskåp till en tvättmaskin via en variabel av typen `object`?

_`device is Washer` är en typ check, `(Washer)device` är typ casting. dvs man kastar typen till en Washer._

**Varför fungerar `washer.StartWash()` när `device.StartWash()` inte gör det?** Hur många tvättmaskiner finns det i exemplet? Jämför med `device is Washer washer`.

_Metoden StartWash() finns bara på objekt av typen Washer._

**Innan du går vidare** – vilka två metoder tror du att du behöver ändra för att lägga till en kaffebryggare?

_Jag behöver göra ändringar i både `ReportAllEnergy(devices)` och i `RunMorningRoutine(devices)`_

## Del 2 – Lägg till en ny apparat

| Vad ändrade jag? | Vad såg jag i morgonrutinen? | Vad såg jag i energirapporten? |
| --- | --- | --- |
| Lade bara till kaffebryggaren i listan |ingenting om kaffe | ingenting om kaffe |
| Uppdaterade även morgonrutinen | då kommer kaffemaskinen med| ingen kaffemaskin|
| Uppdaterade även rapporten |kaffemaskinen kommer med | kaffemaskinen kommer med |

**Räckte det att byta namn på metoderna?** Vad trodde du? Vad sa kompilatorn om den gemensamma loopen och varför?


_jag tror inte att det räcker eftersom device är ett objekt. De har inte TurnOn() och TurnOff().
Kompilatorn sa: fel CS1061: object does not contain a definition for "TurnOn" and no accessible extensiomethod "TurnOn" accepteing a first argument of type "Object" could be found (are you missing a using directive or an assembly reference?) _


- [X] Jag har återställt den fungerande loopen och gjort en commit i Git som jag kan gå tillbaka till i del 7.

## Del 3 – Refaktorera till polymorfism

**Vad hör hemma i `Appliance`?** Ge ett exempel på något som alla apparater har gemensamt och något som hör till en viss apparat.

_Alla apparater har ett namn på märke. CupsPerBrew hör bara till coffee machine._

**Vad hände när du försökte ändra `IsOn` direkt i `Main`?** Hur kan du ändra apparatens tillstånd via dess metoder?

_Det gick inte. jag får meddelande om att det inte finns någon access till set för den propertyn. jag behöver anävnda metoderna TurnOn och TurnOff istället._

## Del 4 – Låt apparaterna ärva från Appliance

**Vad gör `base(brand, room)` i konstruktorn?** Vad gör `base.TurnOn()` i startmetoden?

`base(brand, room)` _skickar värden vidare till basklassen konstruktor._ `base.TurnOn()` _sätter_ `isOn` _till true, propertyn finns på basklassen._

| Test med en ny tvättmaskin | Min gissning före testet | Vad skrevs ut? | Värdet på `IsOn` efter start |
| --- | --- | --- | --- |
| Med `base.TurnOn()` | den skriver ut:"Washing machine: Start washing"|  den skrev ut: "Washing machine: Start washing"|true |
| Utan `base.TurnOn()` |den skriver ut: "Washing machine: Start washing" | det skrev ut: "Washing machine: Start washing"|false |

**Hur förklarar du resultatet?** Vilken metod kunde du ta bort från en subklass och ändå anropa? Var fanns koden som kördes?

_koden som körs finns i basklassen. därför kan man helt ta bort dessa metoder, dvs alla metoder som finns på basklassen kan man ta bort. men de går också att skriva över och ändra genom att använda override_

## Del 5 – Använd en polymorf lista

### Innan du läser förklaringen

**Vilken typ valde du för listan?** Vad hände när du försökte lägga till en sträng?

_Listan ska innehålla objekt av typen Appliance.Eftrsom alla subklasser ärver av den. om jag då lägger till en sträng i listan får jag fel "can not convert string to SmartHome.Appliance"_

**Varför går `device.TurnOn()` att kompilera nu?** Jämför med del 2.

_eftersom device är en Appliance som har den metoden._

**Vilken kod kördes när du följde anropet?**

| Objekt i loopen | Metoden jag hamnade i eller utskriften jag såg |
| --- | --- |
| Tvättmaskinen |jag hamande i tvättmaskinens metod och sen till basklassens metod och sen utskriften i subklassens metod |
| Robotdammsugaren |jag hamande i robotdamsugarens metod och sen till basklassens metod och sen utskriften i subklassens metod |

(var det meningen att de två klasserna skulle ha olika metoder? turnOn() såg likadan ut för tvättmaskinen och damsugaren.)

**Vad avgjorde vilken metod som kördes?** Vilken kod kunde du ta bort ur morgonrutinen och rapporten?

_Typcehcken där jag kollade vad för typ av apparat det var och sedan om den hade en override för den metoden.I en kedja av arv är det den mest specifika klassen som har implemnterat metoden som används.._

### Experiment med basklassen

| Test | Min gissning | Vad hände och varför? |
| --- | --- | --- |
| A. Tvättmaskinens egen energimetod är bortkommenterad |jag får svar 0 eftersom det är angivit i basklassens energi metod. |jag fick 0. den tar basklassens metod som returnerar 0 |
| B. Jag försöker skapa en `Appliance` direkt |ok, inga problem men den får ingen specifik egenskap med sig som cups per brew. |det gick bra. klassen är inte abstract |
| Jag upprepar B när klassen är abstrakt och konstruktorn fortfarande är publik |det går itne att skapa instanser av abstrakta klasser. | jag fick kompileringsfel. får inte skapa en instans av en abstract klass eller interface.|
| Jag gör energimetoden abstrakt medan den saknas i `Washer` | kompileringsfel, den måste implementra den om den inte finns basklassen.| jag får kompileringsfel: Washer does not implement inherited abstract member "Appliance.GetDailyEnegyUsage()"|

**Vilken skillnad gjorde konstruktorns åtkomst?** Jämför `public`, `protected` och `private` för en abstrakt basklass. Vad hände vid anropet från subklassen?

_Mitt svar_

**När passar `virtual` respektive `abstract`?** Använd `GetInfo()` och `GetDailyEnergyUsage()` som exempel. När skulle du upptäcka en bortglömd energimetod i de två varianterna?

_Virtual passar när man vill möjligöra för subklasser att skriva över metoden. Abstract passar när du vill kräva att subklasser implenterar metoden. tex GetDailyEnergy ger inte så mycket för en abstract metod så där behöver subklasserna ha ett eget svar men getInfo så skulle det kunna finnas någon genrell info som passar alla apparater. Det skulle alltså gå att missa att skriva över en virtuell metod men itne att missa en abstrakt metod._

## Del 6 – Skapa en SmartHomeController

**Vad visade statusrapporterna före start, efter start och efter stopp?** Hur kontrollerade du att summan för de fem apparaterna stämde?

_Mitt svar_

**Varför returnerar `GetTotalDailyEnergyUsage()` ett tal?** Ge ett exempel på hur du kan använda resultatet till något annat än en utskrift.

_Mitt svar_

## Del 7 – Lägg till en ny apparat

**Innan jag börjar** – vilken apparat väljer jag och vilka delar av den befintliga koden tror jag behöver ändras?

_Mitt svar_

**Efter testet** – jämför med din commit från del 2.

| Fråga | Kaffebryggaren i del 2 | Min nya apparat i del 7 |
| --- | --- | --- |
| Vilka befintliga metoder behövde jag ändra utöver att lägga till objektet i `Main`? | | |
| Var i koden behövde jag känna till den konkreta apparattypen? | | |

**Vilken lösning skulle du föredra om du fick tio nya apparattyper nästa vecka?** Motivera med ett exempel ur din kod.

_Mitt svar_

## Del 8 – Alla apparater kan inte göra allt

**Vad skulle det innebära för kylskåpet om `Schedule()` låg i `Appliance`?** Varför valde vi ett interface?

_Mitt svar_

**Vad betyder `null` för `NextRun`?** Jämför att anropa `Schedule(...)` med att försöka tilldela `NextRun` ett värde direkt i `Main`. Vilken kontroll vill du att alla bokningar ska gå igenom?

_Mitt svar_

## Del 9 – Hur schemalägger du rätt apparater?

**Vad förväntade du dig av `device.Schedule(time)`?** Varför gav det ett annat resultat än `device.TurnOn()`?

_Mitt svar_

**Hur löste du uppgiften?** Förklara vad du kontrollerar, varför kontrollen behövs och hur du såg att bara avsedda apparater fick en tid.

_Mitt svar_

### Ett objekt, fyra referenser

Fyll i hela kolumnen **Min gissning** med ja eller nej innan du provar någon av raderna. Testa sedan en rad i taget.

| Rad | Kod | Min gissning | Kompilerar? | Varför? |
| --- | --- | --- | --- | --- |
| 1 | `washer.TurnOn();` | | | |
| 2 | `appliance.TurnOn();` | | | |
| 3 | `schedulable.TurnOn();` | | | |
| 4 | `obj.TurnOn();` | | | |
| 5 | `washer.Schedule(time);` | | | |
| 6 | `appliance.Schedule(time);` | | | |
| 7 | `schedulable.Schedule(time);` | | | |
| 8 | `Console.WriteLine(appliance.CapacityKg);` | | | |
| 9 | `Console.WriteLine(obj.GetType().Name);` | | | |

**Hur många tvättmaskiner skapade du?** Vad visade de två sista kontrollerna av `washer.IsOn` och `washer.NextRun == time`? Hur förklarar du det?

_Mitt svar_

## Del 10 – Labb med virtual och override

Sätt tillbaka `virtual` efter test A. Sätt tillbaka `override` när du har provat båda anropen i test B.

| Test | Min gissning | Fel, varning eller utskrift | Min förklaring |
| --- | --- | --- | --- |
| A. Ta bort `virtual` från basklassens `TurnOn()` | | | |
| B. Ta bort `override` i `Washer` och anropa via `Appliance` | | | |
| B. Behåll ändringen i `Washer` men anropa via `Washer` | | | |

**Vad avgör vilka anrop kompilatorn tillåter?** Vad avgör vilken implementation som körs när en virtuell metod har skrivits över?

_Mitt svar_

## Del 11 – Labb med new (frivillig)

| Test | Min gissning | Vilken metod körde `lamp1`? | Vilken metod körde `lamp2`? |
| --- | --- | --- | --- |
| `new` i metoddeklarationen | | | |
| `override` i metoddeklarationen | | | |

**Vad är skillnaden mellan att dölja och att skriva över en metod?**

_Mitt svar_

## Del 12 – Labb med sealed (frivillig)

**Vad hindrade `sealed override` dig från att göra i `PizzaOven`?** Vad fungerade fortfarande? Ge ett exempel på när du skulle vilja låsa en implementation.

_Mitt svar_

## Del 13 – Filtrera med ett interface (frivillig)

**Vad har objekten i den filtrerade listan gemensamt?** Varför kan du läsa `NextRun` utan att göra en ny typkontroll?

_Mitt svar_

## Del 14 – Sök efter en apparat (frivillig)

**Vilka kontroller behövdes?** Vad hände när du sökte efter LG, Electrolux och ett märke som saknades?

_Mitt svar_

## Del 15 – Slututmaning

**Innan jag börjar** – vad tror jag att jag kan återanvända och vad behöver jag skriva själv?

_Mitt svar_

**Efter testet** – fyll i vad ditt program faktiskt visade.

| Kontroll | Mitt resultat |
| --- | --- |
| Luftkonditioneringens måltemperatur i rapporten före och efter ändringen | |
| Start och stopp för hela hemmet | |
| Total förbrukning i kWh per dygn | |
| Vilka apparater fick en tid och vilka hoppades över? | |

**1. Vilka beslut behövde du fatta själv?** Ge ett exempel.

_Mitt svar_

**2. Hur kunde luftkonditioneringen fungera ihop med den befintliga koden?**

_Mitt svar_

**3. Vilka objektorienterade principer använde du?** Visa var de syns i din kod.

_Mitt svar_

## Avslutande frågor

Du kan hänvisa till ett tidigare svar om du redan har förklarat samma sak.

**1. Vad är skillnaden mellan arv och polymorfism i din lösning?**

_Mitt svar_

**2. Hur kan du använda polymorfism utan att skapa en egen gemensam basklass?**

_Mitt svar_

**3. Varför passar en abstrakt klass för `Appliance` och ett interface för `ISchedulable`?**

_Mitt svar_

**4. Hur kan en controller hantera en apparattyp som ännu inte fanns när du skrev den?**

_Mitt svar_

**5. Vilken kod skulle du behöva ändra för att lägga till tio nya apparattyper i morgon?**

_Mitt svar_

## Inför inlämningen

- [ ] Jag har återställt experimenten och kontrollerat att programmet bygger och körs.
- [ ] Jag har testat den färdiga lösningen med alla sju apparaterna.
- [ ] Jag har besvarat de obligatoriska delarna och de avslutande frågorna.
- [ ] Jag har pushat projektfilen, källkoden och `Reflektioner.md` till mitt Git-repo och kontrollerat att filerna finns där.

