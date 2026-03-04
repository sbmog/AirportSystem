# Lufthavns Informationssystem (Airport Info System)

## Introduktion
I denne opgave skal I implementere et system til styring af flyafgange i en lufthavn. Systemet består af et centralt Web API, som flyselskaber benytter til at opdatere flyinformationer, samt en række informationsskærme (konsol-applikationer), der modtager og viser disse opdateringer i realtid via messaging.

## Arkitektur
Systemet skal opbygges med følgende komponenter:
* **Airport Web API:** Et ASP.NET Core Web API (Controller-baseret).
* **Message Broker:** RabbitMQ til distribution af beskeder.
* **Flight Info Screen:** En eller flere konsol-applikationer, der agerer som informationsskærme i lufthavens terminaler.


## Opgavekrav

### 1. Airport Web API
I skal udvikle et Web API, der fungerer som indgangspunkt for flyselskaberne.
* **Endpoint:** Opret et POST-endpoint (f.eks. `api/flights/`), som modtager information om en flyafgang.
* **Data Model:** En flyafgang skal som minimum indeholde:
	* `FlightNumber` (f.eks. "SK123")
	* `Destination` (f.eks. "London LHR")
	* `DepartureTime` (DateTime)
	* `Gate` (f.eks. "A12")
	* `Status` (f.eks. "On Time", "Delayed", "Boarding", "Departed", "Cancelled")
* **Messaging:** Når API'et modtager en opdatering, skal denne sendes som en besked til informationsskærmene via RabbitMQ
* **Endpoint:** Lav også et UPDATE-endpoint, så det er muligt at opdaterer ekstisterende flyafgange, for eksempel DepartureTime eller Status
* **Endpoint:** Endelig skal der også være et DELETE-endpoint, så man kan slette flyafgange.

### 2. RabbitMQ Konfiguration
I skal opsætte RabbitMQ til at håndtere kommunikationen imellem api'et og konsol-applikationerne.

### 3. Flight Info Screen (Console App)
I skal programmere en konsol-applikation, der simulerer en informationsskærm i lufthavnen.
* Applikationen skal forbinde til RabbitMQ og lytte på den relevante kø.
* Når en ny besked modtages, skal skærmen opdateres med de nyeste informationer.
* Layoutet i konsollen skal være læsbart og vise en liste over de aktuelle flyafgange eller den seneste opdatering.

## Bonusopgaver
* Implementer forskellige "skærmtyper" ved hjælp af RabbitMQ `Topics`. Forskellige skærmtyper kunne være indenrigs og udenrigs terminaler. Lav et endpoint eller modificer eksistrerende endpoints, så man kan sende information ud til en bestemt type terminaler.