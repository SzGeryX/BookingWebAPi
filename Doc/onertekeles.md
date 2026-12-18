# Önértékelés – BookingWebAPi

## Mi sikerült

A feladat minden fő követelményét megvalósítottuk. Az adatmodell az előírtaknak megfelelően épül fel és jön létre. A szobákat, vendégeket, szobatípusokat és foglalásokat teljes körűen lehet kezelni, az értékelések rögzíthetők és lekérdezhetők. 

## Mi okozott nehézséget

- Az SQLite sajátosságai: a dátumok szövegként tárolódnak, ezért a foglaltsági kimutatást nyers SQL-lel kellett megoldanunk, hogy az összesítés az adatbázisban maradjon. 
- Az állapotok magyar szövegként tárolódnak az adatbázisban, a kódban angol enum szerepel, ezért értékkonverzióra volt szükség, és a nyers SQL-ben is figyelni kellett rá.
- Az üzleti szabályok és a hibakezelés összehangolása úgy, hogy a státuszkódok mindenhol következetesek legyenek.

## Mit csinálnánk másképp

- Kezelnénk a meg nem érkezett vendégek esetét: most egy megerősített foglalás, amelynek érkezési napja elmúlt, már nem mondható le, nem módosítható és nem törölhető.
- Szobatípus vagy kapacitás módosításakor ellenőriznénk a meglévő foglalásokat.
- A hibakezeléshez szükséges metódusokat és szűrés/lapozás implementációját egy a közös osztályokba szerveznénk, amiből öröklődhetnének a servicek és a controllerek.

## Munkamegosztás


| | Feladatok |
| --- | --- |
| Szentóbi Gergő | Adatbázis, szobatípus és foglalás végpontok, tesztelés, dokumentáció |
| Farkas Márk | Vendégek, szobák, értékelések, kimutatások végpontok|
