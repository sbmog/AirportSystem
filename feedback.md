# Feedback på Lufthavns Informationssystem ✈️

Godt gået! I har leveret en solid løsning, der dækker alle de grundlæggende krav og endda går et skridt videre med PATCH-funktionalitet.

## Hvad fungerer rigtig godt?
- **Komplette Endpoints:** Det er super godt set at inkludere `PUT`, `PATCH` og `DELETE`. Det gør jeres API meget fleksibelt for flyselskaberne.
- **Trådsikkerhed i Konsollen:** Jeg lagde mærke til, at I bruger `lock (listLock)` i jeres konsol-app. Det er meget vigtigt, når man arbejder med asynkrone beskeder, der opdaterer den samme liste. Flot!
- **Præsentation:** `RenderScreen` metoden i konsollen giver et flot og læsbart overblik over flyafgangene.

## Forslag til forbedring

### 1. RabbitMQ Connection Handling
I `FlightsController` opretter I en ny forbindelse til RabbitMQ for hver anmodning:
```csharp
using var connection = await factory.CreateConnectionAsync();
using var channel = await connection.CreateChannelAsync();
```
Dette kan gøre jeres API langsomt, hvis der kommer mange opdateringer. I bør i stedet registrere en `IConnection` som en **Singleton** i jeres `Program.cs` og lade DI håndtere det.

### 2. Delt Modeller (Shared Library)
I har kopieret `Flight.cs` til begge projekter. Hvis I f.eks. vil tilføje et felt som "Terminal", skal I huske at rette det to steder. Overvej at lave et "Airport.Shared" projekt til fælles klasser.

### 3. Navngivning
Husk at give jeres projekter sigende navne fra starten. `ConsoleApp1` fortæller ikke meget om, hvad applikationen gør.

## Bonusopgave (Topics)
I har ikke implementeret Topics endnu, men med jeres nuværende struktur med `isPatch` og `Status = DELETED`, er I rigtig tæt på at kunne udvide systemet til at håndtere f.eks. forskellige terminaler ved at bruge Routing Keys i RabbitMQ.

Fortsæt det gode arbejde! 🚀
