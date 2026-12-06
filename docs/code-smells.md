# Code smells i ReceiptHelper

## Före
1. Code smell: Lång metod (Long Method)
   Var: rad 7–69, hela Make gör allt i en enda metod: hälsning, tid, pris, rabatt, formatering och e-post.
   Åtgärd: Extrahera små privata metoder för hälsning, påbörjade minuter, rabatt, e-postraden och formatering av belopp.

2. Code smell: Otydliga namn (enbokstavsnamn)
   Var: rad 7 (parametrarna n, s, b, t, e, x) och rad 9, 26, 31, 38, 55 (lokala variablerna r, m, p, d, f).
   Åtgärd: Byt namn till till exempel customerName, seconds, bikeId, customerType, email, sendEmail, receipt, startedMinutes, price, discount och amountToPay.

3. Code smell: Magiska tal
   Var: rad 26–27 (60), rad 31–34 (10, 2.5m, 250) och rad 41, 45, 49 (0.1m, 0.2m, 0.5m).
   Åtgärd: Gör konstanter med namn, till exempel SecondsPerMinute och StudentDiscountRate.

4. Code smell: Duplicerad kod
   Var: rad 37, 53 och 56 formaterar belopp på exakt samma sätt, och rad 18 och 23 skriver samma hälsning.
   Åtgärd: Extrahera en metod som formaterar belopp och en metod för hälsningen.

5. Code smell: Duplicerad logik från en annan klass
   Var: rad 26–35 räknar ut priset på egen hand, fast PriceCalculator redan gör det.
   Åtgärd: Anropa PriceCalculator.Calculate(seconds) i stället.

6. Code smell: Primitive obsession
   Var: rad 7 och 39–49, kundtypen är ett heltal 0–3 där man måste veta att 1 betyder student, 2 pensionär och 3 personal.
   Åtgärd: Ersätt heltalet med en enum CustomerType.

7. Code smell: Lång parameterlista och flaggparameter
   Var: rad 7, sex parametrar, och den sista (x) är en bool som styr om e-postraden ska skrivas (rad 57).
   Åtgärd: Samla parametrarna i en record och ge flaggan ett tydligt namn.

8. Code smell: Djup nästling
   Var: rad 10–24 och 57–66, if-satser i flera nivåer.
   Åtgärd: Förenkla villkoren när hälsningen och e-postraden flyttas till egna metoder.

## Efter
Vad blev bättre: Alla namn säger vad de innehåller, och de magiska talen har blivit konstanter. Den långa metoden är uppdelad i Greeting, StartedMinutes, Discount, EmailLine och FormatAmount, och huvudmetoden är kortare än 30 rader. Kundtypen är en enum, priset räknas av PriceCalculator i stället för en egen kopia, och de sex parametrarna är samlade i recorden ReceiptRequest. Klassen heter nu ReceiptBuilder och metoden Build. Alla tolv characterization tests var gröna efter varje steg.

Vad återstår: StartedMinutes räknar fortfarande påbörjade minuter på samma sätt som PriceCalculator, så den logiken finns kvar på två ställen. PriceCalculator skapas med new inuti klassen i stället för att skickas in, vilket gör den svår att byta ut i tester. Kvittot byggs med strängsammanfogning, och testerna har fortfarande otydliga namn som Make_Normal_18Min och ligger i ReceiptHelperTests. En negativ tid ger nu ett undantag från PriceCalculator i stället för ett pris, och det saknas ett test som beskriver det beteendet.

En sak jag medvetet lät vara, och varför: E-postkontrollen i EmailLine använder fortfarande bara Contains("@") i stället för EmailValidator. EmailValidator är strängare, så ett byte skulle ändra vad klassen gör för adresser som anna@stad, och en refaktorisering ska inte ändra beteendet. Det bör göras som en egen ändring med nya tester.
