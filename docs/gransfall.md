# Gränsfall i PriceCalculator

## Värden jag testar
- 0 sekunder: 10 kr. Ingen påbörjad minut, bara upplåsningsavgiften (P1).
- 59 sekunder: 12,50 kr. En påbörjad minut, precis före minutgränsen (P2).
- 1 sekund: 12,50 kr. Den minsta tid som ger en påbörjad minut (P2).
- 60 sekunder: 12,50 kr. Exakt en minut, precis på gränsen (P2).
- 61 sekunder: 15 kr. Precis efter gränsen, så det blir två påbörjade minuter (P2).
- 120 sekunder: 15 kr. Exakt två minuter, på gränsen (P2).
- 121 sekunder: 17,50 kr. Precis efter gränsen, tre påbörjade minuter (P2).
- 5 760 sekunder (96 minuter): 250 kr. 10 + 96 × 2,50 = 250, alltså exakt på taket (P3).
- 5 761 sekunder: 250 kr. Precis efter taket, 97 påbörjade minuter ger 252,50 som begränsas till 250 (P3).
- -1 sekund: ArgumentOutOfRangeException. Precis under den minsta giltiga tiden 0.

## Varför de är intressanta
- 0 och 1 sekund ligger på och precis efter den nedre gränsen, där avgiften går från bara upplåsning till en påbörjad minut.
- 59, 60 och 61 samt 120 och 121 ligger precis före, på och efter minutgränserna. Där syns fel i avrundningen, till exempel heltalsdivision som avrundar nedåt.
- 5 760 och 5 761 ligger på och precis efter taket, så de visar om Math.Min används rätt.
- -1 ligger precis utanför det giltiga området och visar att ogiltig indata avvisas.
