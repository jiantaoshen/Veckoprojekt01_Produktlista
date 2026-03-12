# Veckoprojekt 01 – Produktlista nivå 3
## Sammanfattning av Checkpoint-1-Produktlista.pdf
**Mål**: En konsolapplikation som frågar efter produkter tills användare matar in ”exit” i terminal. 

**Krav**: 

	1.	Användare matar in produktnamn
	2.	Applikationen accepterar endast produktnamn i formatet "bokstäver-siffror", och sifferdelen måste vara ett heltal mellan 200 och 500.
	3.	När användaren matar in ett produktnamn i fel format, visas ett felmeddelande i röd färg.
	4.	När användare matar in ”exit”, skrivs produktnamnen ut och programmet avslutas. 
	5.	Användare kan skriva ”exit” på olika sätt som till exempel: ”     ExiT”.

## Lösning
	1.	Skapa en lista där produktnamn lagras. Vi använder lista eftersom vi inte vet hur många produktnamn användaren matar in. 
	2.	Använd en regular expression för att validera produktnamn. Risken är att en illvillig användare kan fördröja eller frysa applikationen, vilket kallas för en Denial-of-Service-attack. Vi accepterar risken just nu och åtgärdar den i framtiden.
	3.	Använd Console.ForegroundColor för att ändra färg på texten. 
	4.	Använd trim() och toLower() för att acceptera när användaren matar in ”exit” på olika sätt. 

## Test
Mata in olika fel produktnamn. (Lyckades)

![Skärmbild av testet](inputTest.png)

	
