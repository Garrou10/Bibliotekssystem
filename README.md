# Bibliotekssystem

Detta är en inlämningsuppgift för kursen i C# (Objektorienterad Programmering).
Projektet är ett konsolbaserat system för att hantera böcker, medlemmar och utlåning.

## 🚀 Hur man kör projektet
1. Öppna `Bibliotekssystem.sln` i Visual Studio.
2. Se till att **Library.App** är satt som "Startup Project" (Högerklicka på projektet -> Set as Startup Project).
3. Tryck på **Play** (F5) eller kör `dotnet run` i terminalen.
4. Använd menyn för att navigera (siffrorna 1-4).

## 🏗️ Design och Arkitektur
Lösningen är uppdelad i tre projekt för att följa "Separation of Concerns":

* **Library.Core**: Innehåller all affärslogik och klasser (Book, Member, Loan).
* **Library.Tests**: Innehåller enhetstester (xUnit) för att verifiera logiken.
* **Library.App**: Konsolapplikationen som hanterar användarinteraktion.

### Objektorienterade Principer
* **Inkapsling**: lla klasser (t.ex. `Book`) skyddar sina data. `ISBN` kan t.ex. bara sättas vid skapandet (`init`).
* **Komposition**: Jag valde "Alternativ B" (Komposition). `LibrarySystem`-klassen *äger* listorna med böcker och medlemmar.
* **Interfaces**: `ISearchable` används för att både Böcker och Medlemmar ska kunna vara sökbara på ett enhetligt sätt.

## ✅ Tester
Projektet innehåller över 10 enhetstester som täcker:
* Skapande av böcker och medlemmar.
* Låne-logik (datumhantering och `IsOverdue`).
* Sökfunktionalitet.
* Statistikberäkningar.

Alla tester går igenom (Green).

---
Skapad av: [Omar balach]