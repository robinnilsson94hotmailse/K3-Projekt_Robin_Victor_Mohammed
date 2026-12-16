## Val av datastruktur

Vi har valt att använda både List och Dictionary, men för olika uppgifter och instruktioner för källkoden. I List skapar vi objekt för 
evenemang manuellt i koden, med hjälp av klasser och en konstruktor. Varje evenemang objekt har sin ID. Däremot så används Dictionary
för att kunna klistra in alla evenemang objekt från vår List, som uppnås av en foreach-loop, och TryGetValue metod. Varje evenemang objekt
tilldelas sin egen Key i dictionary med hjälp av dess ID property, medan resten av informationen klistras in som value. Det finns också en
if-sats som ska bekräfta att ett evenemang objekt har inte lagts till på grund av dubblett ID. På detta sätt förhindrar vi dubbletter och 
redundans för vår samling av objekt i Dictionary. Detta simulerar primärnycklar för databaser. Rent sammanfattat är Dictionary säkrare
för att förhindra dubbletter och minska risk för redundans av objekt data.

Varför gör vi på detta sättet? Varför kan man inte bara skapa objekten redan i Dictionary, och undvika att använda en List? Anledningen
till varför vi väljer att gå denna väg är att vi ska kunna fånga upp vilka evenemang som vi har råkat skapa med dubblett ID utan att 
programmet kraschar och hamnar i undantag vid exekvering. Genom att lägga nya evenemang objekt i Listan kommer den att kopieras och 
implementeras i Dictionary genom en foreach-loop som upptäcker evenemang objekt med dubblett ID, och noterar och skriver ut text om vilket
evenemang objekt det är. Eftersom Key i denna Dictionary använder integer property ID från evenemang objekt så kommer den upptäcka om två
eller flera evenemang objekt har samma ID. 

Vi tänkte eventuellt implementera en HashSet för en besökares mejl och telefon vid anmälning, eftersom sådan indata ska vara unik för alla
besökare. Dock är detta ett beslut som ska fattas senare.

## Val av sökbar fråga och sammanställning i LINQ

Vi valde att implementera LINQ frågor som ska sammanställa och filtrera evenemang objekt baserad på kategori property för evenemang objekten. 
Kategori property använder också sin egen klass, som ska skapa en viss ID för varje kategori (detta visas dock inte hos evenemang objekt). 
Sammanställningen använder GroupBy och Count() för att kunna visa varje individuell kategori som har evenemang objekt, och hur många objekt
tillhör den. Filtreringen är driven av användares input som söker efter evenemang baserad på kategori. Den är en fråga som använder sig av
Where, OrderBy, och Select för att presentera evenemang baserad på kategori, som använder användares input. Vill använder skriva in "kultur"
som önskad kategori för evenemang visas alla evenemang objekt som tillhör kultur kategori, på smidigt och tydligt sätt. 

Anledningen till varför vi valde kategori property för att kunna filtrera och sammanställa evenemang är på grund av att det är ett rimligt
sätt för att besökaren ska kunna hitta det uppkommande evenemanget de är intresserad i.