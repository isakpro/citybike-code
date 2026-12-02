# Integrationstest: administratörsfunktionen kräver nyckel

## Syfte
Testet ska visa att kundlistan i administratörsfunktionen inte kan hämtas utan en giltig nyckel. Det belägger testfall T11 från lektion 1: obehöriga ska inte komma åt kunduppgifter.

## Förutsättningar
CityBike.Api körs i en testserver i samma process med hjälp av WebApplicationFactory, så ingen riktig server eller databas behövs. Cykeldata kommer från InMemoryBikeRepository, och den giltiga nyckeln är test-admin-key.

## Anrop
GET /api/admin/customers utan huvudet X-Api-Key. Testet heter GetAdminCustomers_WithoutKey_ReturnsUnauthorized och finns i tests/CityBike.Api.Tests/ApiTests.cs.

## Förväntat resultat
Statuskoden ska vara 401 Unauthorized, och inga kundnamn ska skickas tillbaka.

## Hur det körs
Kör `dotnet test tests/CityBike.Api.Tests` från roten av repot. Sista raden ska säga Passed! och Failed: 0.
