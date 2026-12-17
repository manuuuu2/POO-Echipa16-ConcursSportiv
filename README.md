# ÎnscrieriConcursuriSportive — Tema 16 (Proiect POO 2026–2027)

 

Aplicație de consolă în C# (.NET 8) pentru gestionarea înscrierilor la probele unui concurs sportiv, validarea participanților și calcularea clasamentelor pe baza rezultatelor măsurate.

 

## Echipa 16 — Grupa 5.1

* **Todor Marius Fabian**

* **Rogojinaru Filip-Emanuel**

* **Stan Patrik-Adrian**

 

## Împărțirea muncii propusă (săptămâna 12)

 

### Todor Marius Fabian — Probele, solicitările, limitele și persistența

* **Funcționalități:** F2 (Configurarea probelor), F3 (Solicitarea unei înscrieri), regulile R1, R2 și S1

* **Clase / fișiere:** `Proba`, `MomentIncepere`, `ReguliConcurs`, `Concurs.cs`, `Concurs.Solicitari.cs`, `IStorage`, `JsonStorage`

* **Responsabilități tehnice:** Generic Host, Dependency Injection, configurare (`appsettings.json`), persistența datelor în format JSON, validarea datelor și a limitelor

 

### Rogojinaru Filip-Emanuel — Confirmarea, retragerea, participarea și interfața cu consola

* **Funcționalități:** F4 (Confirmarea înscrierii), F5 (Retragerea unei înscrieri proprii), F6 (Pornirea participării), regulile R3, R4 și S2

* **Clase / fișiere:** `Inscriere`, `StatusInscriere`, `DataNasterii`, `Concurs.Participare.cs`, `IUserInterface`, `ConsoleUserInterface`, `AplicatieConsola`, `IComandaMeniu`

* **Responsabilități tehnice:** Ciclul de viață al înscrierii (statusuri și tranziții), interfața cu utilizatorul în consolă, logging (`ILogger`)

 

### Stan Patrik-Adrian — Autentificare, rezultate și clasamente

* **Funcționalități:** F1 (Autentificare), F7 (Înregistrarea și validarea rezultatului), F8 (Consultarea înscrierilor proprii), F9 (Clasament și raport pe probă)

* **Clase / fișiere:** `Utilizator` (`Organizator`, `Participant`), `Rol`, `TipProba`, `RezultatMasurat`, `RegulaClasament` (`RegulaTimp`, `RegulaDistanta`, `RegulaPunctaj`), `Concurs.Rezultate.cs`

* **Responsabilități tehnice:** Moștenire și polimorfism, validarea și compararea rezultatelor, calculul clasamentelor și rapoartelor



## Reguli stabilite de echipă
* **S1:** Solicitările de înscriere se închid cu **24 de ore** înaintea începerii probei (`OreInchidereSolicitari = 24`).
* **S2:** Un participant poate avea maximum **2 probe de timp** neretrase (`MaxProbeDeTimpPerParticipant = 2`).


 

## Diagrama de clase (v1)

![Diagrama de clase v1](diagrama/diagramav1.png)

 

## Tehnologii folosite

* C# / .NET 8

* JSON

* Git și GitHub
