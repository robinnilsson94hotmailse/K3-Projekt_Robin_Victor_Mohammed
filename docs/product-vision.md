## EventFlow – Product Vision ##
### 1. Besökare och problem ###
EventFlow riktar sig till personer som vill hitta kommande evenemang i Malmö. Besökaren ska enkelt kunna upptäcka evenemang, läsa mer om dem och anmäla sitt intresse.
Problemet vi vill lösa är att göra det enklare att hitta relevant information om evenemang och samla anmälningar på ett och samma ställe. Anmälningar ska kunna sparas med hjälp av en backend-applikation.
### 2. Vår första kärna ###
Vid slutet av kursen ska EventFlow ha ett fungerande grundflöde där besökaren kan:

- Se en katalog med kommande evenemang.

- Söka efter evenemang och filtrera dem efter kategori.

- Öppna en detaljvy med information om ett valt evenemang.

- Fylla i ett formulär med namn och e-postadress för att anmäla sig.

- Få sina uppgifter validerade på servern.

- Få anmälan sparad i en SQL Server-databas.

- Se en bekräftelse när anmälan har sparats.

- Systemet ska även kontrollera att evenemanget finns, att anmälan görs innan evenemanget börjar och att samma normaliserade e-postadress inte redan är anmäld till samma evenemang.
### 3. Avgränsningar ###
För att hålla projektet på en rimlig nivå väljer vi att inte bygga följande:

- Betalningsfunktion: Besökaren ska inte kunna betala för evenemang via EventFlow.

- Kapacitetsbegränsningar: Vi hanterar inte antal lediga platser, platsgarantier eller väntelistor.

- Användarkonton: Besökaren behöver inte registrera ett konto eller logga in för att anmäla sig.

- Administrationsgränssnitt: Vi bygger ingen separat funktion för arrangörer att själva skapa eller redigera evenemang.
### 4. Frågor och osäkerheter att följa upp ###
- Hur ska vi hantera avanmälningar om en besökare inte längre vill delta?

(Förslag 1: Varje anmälan får ett unikt boknings-ID som kan användas som referens. Besökaren sparar ID:t när den får bekräftelse och kan använda det senare om den vill avboka, så att rätt plats blir ledig igen i databasen.)
- Hur ska systemet informera besökaren om att anmälningstiden har passerat?

(Förslag 1: Dölj evenemanget när anmälningstiden har gått ut.)

(Förslag 2: Dölj anmälningsknappen och visa en text direkt under den med en funktion som också kontrollerar dagens datum.)
