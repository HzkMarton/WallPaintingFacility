# WallPaintingFacility

![C#](https://img.shields.io/badge/C%23-Programming%20Language-blue)
![.NET](https://img.shields.io/badge/.NET-Framework-blue)
![WPF](https://img.shields.io/badge/WPF-Desktop%20UI-purple)
![XAML](https://img.shields.io/badge/XAML-UI%20Markup-orange)
![Local Database](https://img.shields.io/badge/Local%20Database-Data%20Storage-green)
![JSON](https://img.shields.io/badge/JSON-Level%20Definitions-yellow)
![Pixel Art](https://img.shields.io/badge/Pixel%20Art-Graphics-red)

A **WallPaintingFacility** egy C# WPF alapú asztali alkalmazás, amely pixel art stílusú épületfestő játékot kínál. A projekt helyi adatbázist használ a felhasználói fiókok, profilképek és játékeredmények kezelésére, a pályák pedig JSON fájlokból töltődnek be.

- **Nyelv:** C#
- **Felhasználói felület:** WPF / XAML
- **Adattárolás:** helyi adatbázis
- **Pályadefiníciók:** JSON
- **Grafikák:** pixel art sprite-ok
- **Pálya betöltése:** JSON-alapú pályafájlok

## Funkciók

- Pixel art alapú épületfestő játék
- A pályák JSON fájlokból töltődnek be
- A JSON pályafájl képszámokat vagy sprite-azonosítókat tárol
- A sprite-ok egy másik képfájlból kerülnek kivágásra, majd így töltődnek be a játékba
- A játék végén a pontszám a helyi adatbázisba mentődik
- A mentett eredmény legalább a pontszámot, a lépésszámot és az eltelt időt tartalmazza
- Bejelentkezési és regisztrációs rendszer
- Felhasználói profilkép beállítása és tárolása a helyi adatbázisban
- Az eredmények pálya szerint szűrhetők
- Az eredmények felhasználónév alapján is kereshetők

## Képernyők és felhasználói felület

Az alkalmazás a következő fő képernyőket tartalmazza:

- **Főmenü** — navigáció
- **Bejelentkezés / regisztráció** — fiók létrehozása és belépés
- **Játék / pályaválasztás** — a JSON alapú pályák elérése és indítása
- **Eredmények és keresés** — pontszámok megjelenítése, szűrése és keresése
- **Profil és profilkép kezelése** — felhasználói adatok és profilkép kezelése

## Technológiai stack

| Terület | Technológia |
|---|---|
| Alkalmazás | C# |
| Felhasználói felület | WPF / XAML |
| Adattárolás | Helyi adatbázis |
| Pályadefiníciók | JSON |
| Grafikák | Pixel art sprite-ok |

### Előfeltételek
> [!NOTE]
> - Windows operációs rendszer
> - Visual Studio vagy más C#/.NET fejlesztőeszköz
> - .NET SDK 10
> - A projekt által használt NuGet csomagok, ha szükséges

## Felhasználói fiókok és biztonság

- A regisztráció felhasználónév és jelszó megadásával történik
- A bejelentkezés a helyi adatbázisban tárolt fiókok alapján működik
- A jelszavak nem kerülnek egyszerű szövegként tárolásra
- A jelszókezelés biztonságos módszertant követ
- A profilkép a helyi adatbázisban tárolódik

További ajánlott biztonsági gyakorlatok:

- Erős jelszó-szabályok alkalmazása
- Minden felhasználói input validálása

## Játékmenet

A játékos egy pixel art stílusú épületet fest. A pálya adatai JSON fájlból töltődnek be, amely a szükséges képek vagy sprite-ok azonosítóit tartalmazza. A sprite-ok egy nagyobb sprite sheetből vagy képfájlból kerülnek kivágásra.

A játék végén a rendszer rögzíti a lépésszámot és az eltelt időt. Az eredmény a bejelentkezett felhasználóhoz és az adott pályához kapcsolódik.

## Eredmények kezelése

Az eredmény a játék végén mentésre kerül. A mentett adatok közé tartozik a lépésszám és az eltelt idő.

Az eredmény-kereső felületén az összes eredmény megjeleníthető. Az eredmények pálya szerint szűrhetők, valamint felhasználónév alapján kereshetők.

Példa táblázatos megjelenítés:

|Eredmény Azonosító| Felhasználónév | Pálya | Lépések | Idő |
|---|---|---:|---:|---:|
|`1`| `ArthurKing` | `1` | `17` | `4,72` |

## JSON pályaformátum

A projekt által használt JSON-struktúra példája a következő lehet:

```json
﻿{
  "Id": 0,
  "SpongeX": 1,
  "SpongeY": 1,
  "Blocks": [
    [ 6, 8, 9, 10, 11, 12, 7 ],
    [ 4, 0, 0, 1, 0, 0, 5 ],
    [ 4, 0, 0, 0, 0, 0, 5 ],
    [ 4, 0, 0, 0, 0, 1, 5 ],
    [ 4, 0, 1, 0, 0, 0, 5 ],
    [ 4, 0, 0, 1, 0, 0, 5 ]
  ]
}
```

## Fejlesztés

Hozzájárulás lépései:

1. Forkold a repót.
2. Klónozd a saját forkodat.
3. Hozz létre új branchet.
4. Végezd el a szükséges változtatásokat.
5. Teszteld a módosításokat.
6. Hozz létre pull requestet.

Kódstílus:

- Tiszta és olvasható C# kód.
- Beszédes elnevezések.
- Konzisztens UI-struktúra az XAML fájlokban.

## Licenc

A licencfeltételek részleteiért tekintsd meg a [LICENSE](LICENSE) fájlt.
