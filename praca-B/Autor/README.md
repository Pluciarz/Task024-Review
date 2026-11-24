# Sprawdzian
Czas przeznaczony na wykonanie zadania wynosi **180 minut**.

## Zadanie egzaminacyjne
Wykonaj aplikację konsolową oraz mobilną według wskazań. Wykonaj testy jednostkowe aplikacji konsolowej. Do wykonania aplikacji mobilnej wykorzystaj obrazy umieszczone w katalogu `assets`.

Utwórz folder i nazwij go swoim imieniem i nazwiskiem. W folderze utwórz podfoldery: `konsolowa`, `mobilna`, `testy`.

## Zadanie 1. Aplikacja konsolowa
Napisz program implementujący klasę z narzędziami dla typu łańcuchowego (`string`).

### Założenia do programu
- Program wykonywany w konsoli.
- Klasa ma charakter biblioteki narzędziowej, nie jest przewidziane powoływanie obiektów tej klasy, wszystkie jej metody są statyczne i są widzialne poza klasą.
- Klasa zawiera dwie metody:
    - Metoda licząca wszystkie samogłoski:
        - Jako parametr przyjmuje zmienną typu tekstowego.
        - Zwraca liczbę samogłosek znajdujących się w parametrze.
        - Przez samogłoski rozumie się znaki: `aąeęiouóyAĄEĘIOUÓY`.
        - W przypadku, gdy parametrem jest pusty łańcuch znaków lub `null`, metoda zwraca `0`.
    - Metoda usuwająca powtórzenia znaków występujące obok siebie:
        - Jako parametr przyjmuje łańcuch, w którym będą szukane powtórzenia.
        - Zwraca łańcuch bez powtórzeń.
        - W przypadku, gdy parametrem jest pusty łańcuch lub `null`, metoda zwraca pusty łańcuch.
        - Wszystkie znaki łańcucha są sprawdzane, czy znak następny jest tym samym znakiem. Jeśli tak, jest on pomijany w wyjściowym łańcuchu znaków. Przykłady:

| Łańcuch wejściowy | Łańcuch wyjściowy | Co zostało zmienione? |
|---|---|---|
| `Przykład  tekstu` | `Przykład tekstu` | podwójna spacja → pojedyncza spacja |
| `Abba;;;to zespół` | `Aba;to zespół` | podwójne `bb` → pojedyncze `b`<br>potrójne `;;;` → pojedyncze `;` |

- W programie głównym należy przetestować obie metody, wczytując łańcuch z klawiatury i wyświetlając liczbę samogłosek oraz łańcuch po eliminacji duplikatów.
- Program powinien podejmować zrozumiałą komunikację z użytkownikiem.
- W programie może być zastosowane angielskie lub polskie nazewnictwo.
- Program powinien być **zapisany czytelnie**, z zachowaniem zasad **czystego formatowania kodu**, należy stosować **znaczące nazwy zmiennych, klasy i metod**.

Wykonaj zrzuty ekranu dokumentujące wykonanie programu w konsoli. Zrzuty ekranu powinny obejmować cały obszar ekranu, z widocznym paskiem zadań oraz środowiskiem programistycznym. Liczba zrzutów ekranu powinna odpowiadać wszystkim możliwym interakcjom użytkownika z programem. Zrzuty ekranu zapisz w folderze `konsolowa` pod nazwami `konsola1.png`, `konsola2.png`, itd.

Kod aplikacji przygotuj do oddania. W folderze `konsolowa` powinien znaleźć się cały folder projektu aplikacji konsolowej oraz zrzuty ekranu.

## Zadanie 2. Aplikacja mobilna
Za pomocą środowiska programistycznego dostępnego na stanowisku egzaminacyjnym wykonaj aplikację mobilną do rzutu kośćmi oraz uruchom ją w dostępnym emulatorze systemu mobilnego (np. Pixel 7). Do zbudowania aplikacji zastosuj obrazy `kosc0.png` - `kosc6.png` z katalogu `assets`. Obraz `kosc0.png` przedstawia kość bez oczek (wartość `0`).

Aplikacja składa się z dwóch stron: **strony głównej**, na której użytkownik wybiera ustawienia rzutu, oraz **strony z wynikiem losowania**.

![Obraz 1](.github/assets/welcome_screen.png)

**Obraz 1.** Strona główna w stanie początkowym oraz wynik rzutu jedną kością.

![Obraz 2](.github/assets/another-view.png)

**Obraz 2.** Strona główna po zmianie ustawień (6 kości, z uwzględnieniem zera) oraz wynik losowania.

Stany aplikacji zostały przedstawione na obrazach 1 i 2. W zależności od zastosowanego środowiska programistycznego oraz emulowanego systemu widok może **nieznacznie się różnić**.

### Elementy strony głównej
- Tytuł strony: *„Strona główna”*.
- Napis o treści *„Iloma kośćmi chcesz rzucić?”*.
- Napis z aktualnie wybraną liczbą kości, wartość początkowa `1`.
- Suwak (kontrolka `Slider`) o wartości minimalnej `1` i maksymalnej `9`.
- Napis o treści *„Uwzględniać wartość zero?”*, a pod nim przełącznik (kontrolka `Switch`), domyślnie wyłączony.
- Przycisk o treści *„Rzuć kośćmi”*.
- Rozmieszczenie elementów zgodne z obrazami 1 i 2.

### Elementy strony z wynikiem losowania
- Tytuł strony: *„Losowanie”*, w pasku nawigacji widoczny przycisk powrotu (strzałka).
- Napis *„Wylosowana wartość: ”*, dalej suma oczek wszystkich kości.
- Obrazy kości - tyle, ile wybrano na stronie głównej, rozmieszczone **po trzy w wierszu**.
- Napis *„Ostatnie losowanie: ”*, dalej czas losowania w formacie `HH:mm:ss.fff` (np. `17:42:21.400`).
- Na dole strony dwa przyciski obok siebie: *„Losuj ponownie”* oraz *„Powrót”*.
- Rozmieszczenie elementów zgodne z obrazami 1 i 2.

### Działanie aplikacji
- Przesuwanie suwaka zmienia liczbę kości wyświetlaną w napisie nad suwakiem. Wartość jest zawsze **liczbą całkowitą**.
- Po wciśnięciu przycisku *„Rzuć kośćmi”*:
    - Aplikacja przechodzi na stronę *„Losowanie”*.
    - Od razu losowane są wartości dla tylu kości, ile wybrano suwakiem:
        - gdy przełącznik *„Uwzględniać wartość zero?”* jest **wyłączony** - liczby z zakresu od `1` do `6`,
        - gdy przełącznik jest **włączony** - liczby z zakresu od `0` do `6`.
    - Dla każdej kości wyświetlany jest obraz odpowiadający wylosowanej wartości: `kosc<wartość>.png`, np. dla wartości `3` - `kosc3.png`, dla wartości `0` - `kosc0.png`.
    - Liczona jest suma oczek wszystkich kości i wyświetlana w napisie *„Wylosowana wartość: ”*.
    - W napisie *„Ostatnie losowanie: ”* wyświetlany jest czas wykonania losowania.
- Po wciśnięciu przycisku *„Losuj ponownie”* losowanie jest powtarzane z tymi samymi ustawieniami (liczba kości, uwzględnianie zera) - aktualizowane są obrazy, suma oraz czas losowania.
- Po wciśnięciu przycisku *„Powrót”* lub strzałki w pasku nawigacji aplikacja wraca na stronę główną. Wybrane wcześniej ustawienia (pozycja suwaka i stan przełącznika) **zostają zachowane**.

Przykład interakcji (obraz 2): wybrano 6 kości z uwzględnieniem zera, wylosowano wartości `0, 3, 6, 1, 2, 1`, wyświetlono obrazy `kosc0.png, kosc3.png, kosc6.png, kosc1.png, kosc2.png, kosc1.png` oraz sumę oczek równą `13` (0 + 3 + 6 + 1 + 2 + 1 = 13).

### Założenia aplikacji
- Interfejs użytkownika zapisany w języku XAML.
- Strona główna: rozkład liniowy wertykalny (Stack lub inny o tej idei), marginesy wewnętrzne strony `10`.
    - Napis z pytaniem o liczbę kości: wyśrodkowany, rozmiar czcionki `16`.
    - Napis z liczbą kości: wyśrodkowany, rozmiar czcionki `30`.
    - Napis i przełącznik dotyczące zera umieszczone we wspólnym, zagnieżdżonym rozkładzie wertykalnym z marginesem górnym i dolnym `20`. Przełącznik wyrównany do lewej.
    - Przycisk *„Rzuć kośćmi”* wypełnia całą szerokość strony.
- Strona z wynikiem losowania: marginesy wewnętrzne strony `10`.
    - Napis z wylosowaną wartością: wyśrodkowany, rozmiar czcionki `20`.
    - Obrazy kości w siatce o trzech kolumnach.
    - Napis z czasem losowania: wyśrodkowany, kursywa, rozmiar czcionki `11`, kolor czcionki `#757575`.
    - Przyciski przylegają do dolnej krawędzi strony, mają równą szerokość i odstęp `10`. Przycisk *„Losuj ponownie”*: kolor tła `#512BD4`, przycisk *„Powrót”*: kolor tła `#424242`.
- Aplikacja powinna być **zapisana czytelnie**, z zachowaniem zasad **czystego formatowania kodu**, należy stosować **znaczące nazwy zmiennych i funkcji**.

Podejmij próbę kompilacji i emulacji aplikacji. Wykonaj zrzuty ekranowe dokumentujące wszystkie stany aplikacji *(co najmniej: stan początkowy, zmiana liczby kości i przełącznika, wynik losowania, po wciśnięciu „Losuj ponownie”, po powrocie na stronę główną)*. Zrzuty zapisz w folderze `mobilna` pod nazwami `mobilna1.png`, `mobilna2.png`, itd. Wszystkie zrzuty muszą zawierać cały obszar ekranu z paskiem zadań i środowiskiem programistycznym.

Kod aplikacji przygotuj do oddania. W folderze `mobilna` powinien znaleźć się cały folder projektu aplikacji mobilnej oraz pliki ze zrzutami.

## Zadanie 3. Testy jednostkowe
Wykonaj testy jednostkowe aplikacji konsolowej - obu metod klasy z narzędziami dla typu łańcuchowego. Do napisania testów wykorzystaj bibliotekę do testów jednostkowych dostępną na stanowisku egzaminacyjnym (np. MSTest, xUnit, NUnit). W testach jednostkowych należy rozważyć następujące przypadki testowe:
- Czy metoda licząca samogłoski zwraca poprawną liczbę samogłosek dla przykładowego tekstu (np. `Przykład tekstu` → `4`)
- Czy metoda licząca samogłoski zwraca `0`, gdy parametrem jest pusty łańcuch lub `null`
- Czy metoda usuwająca powtórzenia zwraca łańcuch bez powtórzeń dla przykładów z tabeli w zadaniu 1
- Czy metoda usuwająca powtórzenia zwraca pusty łańcuch, gdy parametrem jest pusty łańcuch lub `null`

W testach nazwy metod testujących należy dobrać tak, aby wyrażały cel danego testu. Nazwy metod należy zapisać zgodnie z przyjętą konwencją nazewnictwa. **Każdy przypadek autor powinien być sprawdzany oddzielną metodą** *(dopuszczalne jest sprawdzenie kilku danych wejściowych w jednej metodzie za pomocą testów parametryzowanych)*.

Po napisaniu metod testujących uruchom wszystkie metody. Wykonaj zrzuty ekranu dokumentujące uruchomienie testów, zrzuty zapisz w folderze `testy` pod nazwami `test1.png`, `test2.png`, itd. Na zrzutach powinny być widoczne wyniki działania metod testujących. Zrzuty ekranu powinny obejmować cały obszar ekranu, z widocznym paskiem zadań oraz środowiskiem programistycznym.

Projekt testów przygotuj do oddania. W folderze `testy` powinien znaleźć się cały folder projektu z testami jednostkowymi oraz zrzuty ekranu.

## Dokumentacja
Utwórz plik tekstowy z dokumentacją i nazwij go `egzamin`. Dokument powinien zawierać informacje o narzędziach wykorzystanych na sprawdzianie:
- Nazwę systemu operacyjnego
- Nazwy środowisk programistycznych
- Nazwę emulatora dla aplikacji mobilnej
- Nazwy języków programowania

Dokument `egzamin` zapisz w folderze z imieniem i nazwiskiem.

**UWAGA:** W folderze z imieniem i nazwiskiem powinny się znajdować foldery: `konsolowa`, `mobilna`, `testy` oraz plik `egzamin`. W folderze `konsolowa`: cały projekt aplikacji konsolowej i zrzuty ekranu. W folderze `mobilna`: cały projekt aplikacji mobilnej i zrzuty ekranu. W folderze `testy`: cały projekt z testami jednostkowymi i zrzuty ekranu.

**Przed spakowaniem** zamknij Visual Studio oraz usuń z projektów katalogi `bin` oraz `obj`. Cały folder z imieniem i nazwiskiem spakuj do jednego archiwum zip podpisanego imieniem i nazwiskiem.

## Kryteria oceniania
Ocenie podlegać będą 4 rezultaty:
- implementacja, kompilacja, uruchomienie programów,
- aplikacja konsolowa,
- aplikacja mobilna,
- testy aplikacji.
