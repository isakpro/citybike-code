# Acceptanstest för CityBike

## US1 Registrera konto

Scenario: Registrera konto som fyller 18 år i dag
  Given dagens datum är 19 mars 2026
  And kunden är född 19 mars 2008 och har e-postadressen anna@stad.se
  When kunden skickar in registreringen
  Then skapas kontot
  And kunden kan logga in med anna@stad.se
Spårbarhet: US1, T9
Nivå om det automatiseras: enhetstest

Scenario: Registrera konto dagen innan 18-årsdagen
  Given dagens datum är 19 mars 2026
  And kunden är född 20 mars 2008 och har e-postadressen bo@stad.se
  When kunden skickar in registreringen
  Then nekas registreringen med meddelandet "Du måste vara minst 18 år"
  And inget konto skapas för bo@stad.se
Spårbarhet: US1, T9
Nivå om det automatiseras: enhetstest

Scenario: Registrera konto med ogiltig e-postadress
  Given kunden är född 1 januari 1990
  And kunden har angett e-postadressen anna@
  When kunden skickar in registreringen
  Then nekas registreringen med meddelandet "Ogiltig e-postadress"
  And inget konto skapas
Spårbarhet: US1, T13
Nivå om det automatiseras: enhetstest

## US2 Boka och låsa upp

Scenario: Boka en ledig cykel med fullt batteri
  Given cykel 1 har status Available och 82 procent batteri
  When kunden bokar cykel 1
  Then låses cykel 1 upp
  And upplåsningskommandot skickas exakt en gång
Spårbarhet: US2, B1
Nivå om det automatiseras: enhetstest

Scenario: Boka en cykel som redan är bokad
  Given cykel 2 har status Booked och 64 procent batteri
  When kunden försöker boka cykel 2
  Then visas meddelandet "Cykeln är inte ledig"
  And ingen upplåsning skickas
Spårbarhet: US2, B3
Nivå om det automatiseras: enhetstest

Scenario: Boka en cykel med för lite batteri
  Given cykel 3 har status Available och 9 procent batteri
  When kunden försöker boka cykel 3
  Then visas meddelandet "Batteriet är för lågt"
  And ingen upplåsning skickas
Spårbarhet: US2, B4
Nivå om det automatiseras: enhetstest

Scenario: Låsa upp en riktig cykel via appen
  Given cykel 1 står i ett ställ med status Available och 82 procent batteri
  When kunden bokar cykel 1 i kundappen
  Then öppnas låset på cykel 1 inom 10 sekunder
  And appen visar att cykel 1 är upplåst
Spårbarhet: US2, B1, T5
Nivå om det automatiseras: manuellt acceptanstest

## US3 Se priset

Scenario: Se priset efter en resa på 61 sekunder
  Given kunden har låst upp cykel 1
  When kunden lämnar tillbaka cykel 1 efter 61 sekunder
  Then visas priset 15,00 kr
Spårbarhet: US3, P2
Nivå om det automatiseras: integrationstest

Scenario: Se priset efter en resa på 100 minuter
  Given kunden har låst upp cykel 1
  When kunden lämnar tillbaka cykel 1 efter 100 minuter
  Then visas priset 250,00 kr
Spårbarhet: US3, P3, T2
Nivå om det automatiseras: integrationstest

Scenario: Fråga efter priset för en negativ tid
  Given API:et för priser är igång
  When ett pris begärs för -5 sekunder
  Then svarar API:et med statuskoden 400 Bad Request
  And inget pris visas
Spårbarhet: US3, P1
Nivå om det automatiseras: integrationstest

## US4 Få kvitto

Scenario: Kvitto med studentrabatt
  Given kunden Anna är student och har e-postadressen anna@example.com
  And Anna har cyklat cykel 7 i 18 minuter
  When Anna lämnar tillbaka cykel 7
  Then får Anna ett kvitto till anna@example.com
  And kvittot visar "Tid: 18 påbörjade minuter", "Pris före rabatt: 55,00 kr", "Rabatt: 5,50 kr" och "Att betala: 49,50 kr"
Spårbarhet: US4
Nivå om det automatiseras: systemtest

Scenario: Kvitto med ogiltig e-postadress skickas inte
  Given kunden Anna har e-postadressen anna.example.com
  And Anna har cyklat cykel 7 i 18 minuter
  When Anna lämnar tillbaka cykel 7
  Then skickas inget kvitto
  And kvittot innehåller raden "Ingen giltig e-postadress, kvittot skickas inte"
Spårbarhet: US4
Nivå om det automatiseras: enhetstest

Scenario: Kvittot kommer fram och går att läsa
  Given kunden Bo är pensionär och har e-postadressen bo@example.com
  And Bo har cyklat cykel 7 i 18 minuter
  When Bo lämnar tillbaka cykel 7
  Then finns ett kvitto i inkorgen för bo@example.com inom 5 minuter
  And kvittot visar "Rabatt: 11,00 kr" och "Att betala: 44,00 kr"
Spårbarhet: US4
Nivå om det automatiseras: manuellt acceptanstest

## US5 Underhåll av cykel

Scenario: Boka en cykel som är på underhåll
  Given teknikern har markerat cykel 4 som Maintenance
  When kunden försöker boka cykel 4
  Then visas meddelandet "Cykeln är inte ledig"
  And ingen upplåsning skickas
Spårbarhet: US5, B3
Nivå om det automatiseras: enhetstest

Scenario: Boka en cykel efter avslutat underhåll
  Given cykel 4 har status Maintenance och 90 procent batteri
  And teknikern har ändrat status för cykel 4 till Available
  When kunden bokar cykel 4
  Then låses cykel 4 upp
Spårbarhet: US5, B1
Nivå om det automatiseras: systemtest

## US6 Skydd av kunduppgifter

Scenario: Hämta kundlistan utan nyckel
  Given API:et är igång
  When GET /api/admin/customers anropas utan huvudet X-Api-Key
  Then svarar API:et med statuskoden 401 Unauthorized
  And inga kundnamn skickas tillbaka
Spårbarhet: US6, T11
Nivå om det automatiseras: integrationstest

Scenario: Hämta kundlistan med giltig nyckel
  Given API:et är igång
  When GET /api/admin/customers anropas med huvudet X-Api-Key satt till test-admin-key
  Then svarar API:et med statuskoden 200 OK
  And svaret innehåller "Anna Svensson" och "Bo Karlsson"
Spårbarhet: US6
Nivå om det automatiseras: integrationstest

Scenario: Hämta kundlistan med fel nyckel
  Given API:et är igång
  When GET /api/admin/customers anropas med huvudet X-Api-Key satt till fel-nyckel
  Then svarar API:et med statuskoden 401 Unauthorized
Spårbarhet: US6, T11
Nivå om det automatiseras: integrationstest

## Reflektion
Upplåsningen av en riktig cykel via appen och kvittot som ska komma fram i en riktig inkorg måste köras manuellt, eftersom de beror på fysisk hårdvara och en extern e-posttjänst och dessutom kräver att en människa bedömer om låset öppnas och om kvittot går att läsa.
