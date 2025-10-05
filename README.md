# DR API Opgave

Dette projekt er lavet som en del af en kodeopgave til et jobinterview.  

## Projektbeskrivelse

API’et indhenter data fra:
- **Kanaler:** `https://production-cdn.dr-massive.com/api/channels/195869`
- **Programmer:** `https://production-cdn.dr-massive.com/api/schedules`

Der implementeres tre endpoints:

1. **GET /api/channels**  
   Returnerer en liste af kanaler med følgende felter:
   - Kanalnavn  
   - Kanal-ID  
   - Om kanalen er en DR-kanal

2. **GET /api/programs/dr/current**  
   Returnerer en liste af programmer, der afspilles lige nu på DR’s kanaler.

3. **GET `/api/programs/{channelId}/search?tag=SEARCH_TERM`**  
   Tager imod kanal-ID og et søgeord/tag og returnerer kanalens programmer for i dag, som matcher søgeordet.  

## Kør projektet lokalt

1. Åbn en terminal og naviger til projektets rodmappe.  
2. Sørg for, at du har .NET SDK installeret:
```bash
dotnet --version
```
Byg projektet:
```bash
dotnet build
```
Kør projektet:
```
dotnet run
```

API’et kører som udgangspunkt på:
http://localhost:5000/

Test endpoints ved at åbne fx:
http://localhost:5000/api/channels