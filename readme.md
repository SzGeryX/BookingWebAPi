# BookingWebAPi

## Indítás

- Függőségek: .NET 10 SDK, Visual Studio az ASP.NET csomaggal.
- `git clone https://github.com/SzGeryX/BookingWebAPi`
- Visual Studioval
    1. Indítsuk el a `BookingWebAPi.slnx` fájlt a Visual Studioval.
    2. Az `F5` billentzű megnyomásával indítható el a project.
- cmd-ből
    1. `cd BookingWebAPi`
    2. `dotnet restore`
    3. `dotnet run --launch-profile https`
- A Swagger a `https://localhost:7224/swagger/index.html` url-en érhető el.

## Tesztelés

 A project elindítása után a `Doc/BookingWebAPi.http` fájl kérései fentről lefelé futtatva (Visual Studióban a "Send request" gombbal). Minden kérés címe tartalmazza a várt státuszkódot.


## Adatmodell

```mermaid
erDiagram
    RoomType ||--o{ Room : "tartalmaz"
    Room ||--o{ Booking : "foglalják"
    Guest ||--o{ Booking : "foglal"
    Booking ||--o| Review : "értékelik"

    RoomType {
        int Id PK
        string Name
        int Capacity
        double PricePerNight
        string Description
    }
    Room {
        int Id PK
        int Number
        int Floor
        int RoomTypeId FK
        bool IsActive
    }
    Guest {
        int Id PK
        string Name
        string Email
        string PhoneNumber
        datetime RegisteredAt
    }
    Booking {
        int Id PK
        int GuestId FK
        int RoomId FK
        datetime CheckInDate
        datetime CheckOutDate
        int NumberOfGuests
        string Status
        double TotalPrice
        datetime CreatedAt
    }
    Review {
        int Id PK
        int BookingId FK
        int Rating
        string Comment
        datetime CreatedAt
    }
```


A foglalás állapota az adatbázisban **magyar** szövegként van tárolva, az API **angol** nevekkel dolgozik:

| API | Adatbázis |
|---|---|
| Pending | függő |
| Confirmed | megerősített |
| CheckedIn | bejelentkezett |
| CheckedOut | kijelentkezett |
| Cancelled | lemondott |

## Törlési viselkedés és indoklás

| Kapcsolat | Viselkedés | Indok |
|---|---|---|
| RoomType → Room | Restrict | Használatban lévő szobatípus nem törölhető, így nem maradnak szobák típus nélkül. |
| Room → Booking | Restrict | A foglalási előzmények nem veszhetnek el. Szoba törlése helyett inaktiválni kell. |
| Guest → Booking | Restrict | A vendég foglalásai és a bevételi adatok megmaradnak. |
| Booking → Review | Cascade | Az értékelésnek foglalás nélkül nincs értelme. |

Az API a Restrict törléseket előre ellenőrzi, és a `409 Conflict` státuszkóddal válaszol. Foglalás függő vagy lemondott állapotban törölhető.

## Hozzáadott üzleti szabályok

- Múltbeli érkezésre nem lehet foglalni. → 401
- Csak függő vagy megerősített foglalás módosítható. → 409
- Csak függő vagy lemondott foglalás törölhető. → 409
- Szoba nem inaktiválható, ha van lezáratlan, jövőbeli foglalása. → 409

## Státuszkódok

| Kód | Mikor |
|---|---|
| 200, 201, 204 | sikeres lekérdezés / létrehozás / módosítás vagy törlés |
| 400 | hibás kérés: érvénytelen mező, hibás dátumok, nem létező hivatkozott vendég vagy szoba, üzleti szabály megsértése |
| 404 | nem létező erőforrás |
| 409 | ütközés: átfedő foglalás, duplikált egyedi érték, érvénytelen állapotváltás, függő adat miatt nem törölhető |

## Végpontok

| Metódus | Útvonal | Leírás |
|---|---|---|
| GET, POST | `/api/RoomTypes` | szobatípusok listája / új szobatípus |
| GET, PUT, DELETE | `/api/RoomTypes/{id}` | egy szobatípus |
| GET, POST | `/api/Rooms` | szobák listája / új szoba |
| GET | `/api/Rooms/available` | szabad szobák listája |
| GET, PUT, DELETE | `/api/Rooms/{id}` | egy szoba |
| GET, POST | `/api/Guests` | vendégek / új vendég |
| GET, PUT, DELETE | `/api/Guests/{id}` | egy vendég |
| GET, POST | `/api/Bookings` | foglalások listája / új foglalás |
| GET, PUT, DELETE | `/api/Bookings/{id}` | egy foglalás |
| PATCH | `/api/Bookings/{id}/status` | foglalás állapotának változtatása, body: `{ "status": "Confirmed" }` |
| GET, POST | `/api/Reviews` | értékelések listája / új értékelés |
| GET | `/api/Reviews/{id}` | egy értékelés |
| GET | `/api/Reports/occupancy` | szobatípusonkénti foglaltság |
| GET | `/api/Reports/revenue` | havi bevétel (from, to), a lemondott foglalások nélkül |
| GET | `/api/Reports/room-ratings` | szobánkénti átlagos értékelés |
| GET | `/api/Reports/top-guests` | a legtöbbet foglaló vendégek |

A listák lapozhatók és rendezhetők: `page`, `pageSize`, `sortBy`, `descending`.

## Szerkezet

- `Model/`: adatbázis-entitások
- `DTOs/`: az API be- és kimeneti objektumai, entitást nem adunk vissza
- `Data/`: DbContext, megszorítások, kezdeti adatok
- `Services/`: az üzleti szabályok
- `Controllers/`: a HTTP réteg
- `Migrations/`: az adatbázis migrációi

## Felhasznált források

- Microsoft Learn: ASP.NET Core és Entity Framework Core dokumentáció
- A kód egy részében megírásában a Claude segített, a kódot átnéztük, kipróbáltuk és igyekeztünk megérteni.
- StackOverflow

## [Önértékelés](/Doc/onertekeles.md)