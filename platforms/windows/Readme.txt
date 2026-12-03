Mespeak 1.44.05 r41 - Windows 32-bit (x86)
====================================

r41: Mespeak display name, Sonic multiplier ×1–×10, and Polish dictionary updates.
r41: Nazwa Mespeak, mnożnik Sonica ×1–×10 i poprawki słownika polskiego.

r40: Polish noun stress corrections include sataniście, pianiście and soliście.
The default dictionary retains careful verb stress. The complete alternative
dictionary in the source repository's mydict directory adds the agreed regular
colloquial stress for past and conditional forms. Genuine errors are corrected
in both styles; existing numeric styles and speech controls are retained.

r40: Poprawiono akcent rzeczowników, m.in. sataniście, pianiście i soliście.
Domyślny słownik zachowuje staranne akcentowanie czasowników. Pełny słownik
alternatywny w katalogu mydict repozytorium źródłowego dodaje uzgodniony regularny
akcent potoczny form przeszłych i przypuszczających. Rzeczywiste błędy poprawiono
w obu wersjach; zachowano dotychczasowe warianty liczb i sterowanie mową.

r39: Opening/cancelling setup leaves voices intact. Upgrades preserve selected
voices, their SAPI IDs and modulation, with rollback after a handled registry
failure. Vario keeps surviving voice IDs. Live rate/volume changes now affect
active SAPI speech in all speed modes; Stop discards buffered speech.
Unchanged audible settings preserve static PCM. Live volume amplification uses
the initial 16-bit render, so rounding/clipping can be amplified. Initial mute
allows later unmute and can have slightly different silent timing from r38.
Dictionaries and Sonic defaults are unchanged. With extended range off, only
a live rate change can use Sonic within the ordinary range; static speech stays native.

r39: Otwarcie/anulowanie instalatora nie usuwa głosów. Aktualizacja zachowuje
wybór głosów, ich identyfikatory SAPI i modulację; obsługiwany błąd rejestru
przywraca poprzednie wpisy. Vario zachowuje identyfikatory pozostałych głosów.
Szybkość i głośność można zmienić w trakcie mowy we wszystkich trybach;
Stop odrzuca buforowaną mowę. Bez zmiany słyszalnych ustawień PCM jest zachowany.
Zwiększanie głośności w trakcie mowy może uwydatnić zaokrąglenia/przesterowanie
początkowego renderowania 16-bitowego. Początkową ciszę można wyłączyć w trakcie
mowy; jej długość może minimalnie różnić się od r38. Słowniki i domyślne
ustawienia Sonica pozostają bez zmian. Przy wyłączonym rozszerzonym zakresie
Sonic może obsłużyć zmianę szybkości w trakcie mowy w zwykłym zakresie;
niezmieniana mowa pozostaje natywna.

r38: Vario blocks Apply after a failed load, prepares settings before changing
voices and rolls its registry entries back on a recoverable save failure.
Concurrent edits in the same Windows session require a reload. Voice gender
comes from voice/variant definitions. The CLI writes raw binary PCM to stdout.
Sonic remains off for new settings. See mydict in the source repository for
the alternative complete Polish dictionary.

r38: Vario blokuje Zastosuj po błędzie odczytu, przygotowuje ustawienia przed
zmianą głosów i przywraca własne wpisy rejestru po obsługiwalnym błędzie zapisu.
Równoległe zmiany w tej samej sesji Windows wymagają odświeżenia. Płeć głosu
pochodzi z definicji głosu/wariantu. CLI zapisuje binarny PCM do stdout.
Sonic pozostaje wyłączony w nowych ustawieniach. Alternatywny pełny polski
słownik znajduje się w mydict w repozytorium źródłowym.

r37: Vario publishes checkbox state changes and native partial tree selections.
Fresh settings have Sonic disabled; explicit existing choices are retained.
Polish ASCII '-' is named minus. Existing bracket names remain unchanged.

r37: Vario udostępnia zmiany zaznaczenia pól i częściowe zaznaczenie języków.
W nowych ustawieniach Sonic jest wyłączony; zapisane wybory są zachowane.
Polski znak ASCII '-' ma nazwę minus. Nazwy nawiasów pozostają bez zmian.

r36: The ziścić/ziszcz- family uses separate hard z and i, including nie- forms.
The soft ź assumption for nieziszcz- in r35 was incorrect and is superseded.
Sing-family and all other approved settings/pronunciations are retained.

r36: Rodzina ziścić/ziszcz- ma twarde z i osobne i, także w formach z nie-.
Miękki wyjątek nieziszcz- z r35 był błędny i został zastąpiony tą poprawką.
Poprawka sing- oraz pozostałe uzgodnione wymowy i ustawienia są zachowane.

Historical r35 notes below: the soft ź statement is superseded by r36.
Historyczny opis r35 poniżej: informację o miękkim ź zastąpiła poprawka r36.

r35: Polish sing/singing/singer use the requested soft onset; singiel and
the singl- family retain hard s. Existing synthesis and Vario settings remain.
The nieziszcz- family preserves voiced soft ź after the nie- prefix.
Build and installer output consistently use the central material directory.

r35: Sing/singing/singer mają miękki początek. Singiel i rodzina singl-
zachowują twarde s. Działanie syntezy i ustawienia Vario pozostają zachowane.
Rodzina nieziszcz- zachowuje dźwięczne, miękkie ź po przedrostku nie-.
Wyniki kompilacji i instalatory korzystają z centralnego katalogu materiałów.

r34: Safe shared SAPI/core teardown and reinitialization; dynamic voice catalogs
remove the old 150-entry overflow without dropping languages or variants.
Dictionary data, Vario UI and speed settings are unchanged.

r34: Bezpieczne zwalnianie wspólnych zasobów SAPI/rdzenia i ponowna inicjalizacja.
Dynamiczny katalog usuwa przepełnienie dawnej tablicy 150 głosów, bez obcinania
języków ani wariantów. Słowniki, interfejs Vario i szybkość pozostają bez zmian.

English
-------
This edition provides the native 32-bit (x86) SAPI 5 engine and the command-line
synthesizer in command_line. The 32-bit (x86) and 64-bit (x64) editions can coexist;
a SAPI application uses voices matching its own architecture.

The optional Vario application is selected by default in the installer and
appears in the eSpeak Start menu group. It manages installed SAPI languages,
voice variants and per-voice inflection without reinstalling eSpeak. Vario
requires .NET Desktop Runtime 10 x86, which is not bundled. If it is
missing, the standard Windows .NET host offers its download. The native speech
engine itself does not require .NET. Voice registration requires administrator
rights. If Vario was omitted, re-run the installer to add it.

Expand a language to choose individual voices, or check the language to select
all of them. A partial selection has an intermediate checkbox state. Delete
asks before removing the current installed voice; Shift+Delete omits that
confirmation. Remove selected always asks. Apply saves pending voice and speed
changes. Inflection adjusts pitch variation, not the base pitch.

Sonic is initially disabled when no saved INI or legacy choice exists. Explicit
saved on/off choices are preserved. Voices added later use the installation's
saved setting. Enable the extended speed range to use the selected Sonic mode.
Speed modes: smooth (initially selected), NVDA-style x3, and legacy upper-range boost.
Smooth covers 80-1350 words per minute, retaining native articulation up to 300;
above 300 Sonic progressively shortens the audio. Existing saved speed settings
are preserved. Disabling the extended speed range restores ordinary eSpeak
speed control. Restart SAPI clients after applying changes if necessary.

Use Alt or F 10 for Settings: light/dark theme, system/English/Polish interface,
and optional usage hints. System selects Polish only for Polish Windows UI;
other languages use English. Essential labels, states and errors remain when
hints are hidden. Appearance changes preserve pending edits and tree selection.

Own preferences are stored atomically in vario.ini beside Vario.exe and
espeak_sapi.dll, with no AppData fallback. Legacy registry speed preferences
are migrated without deleting their originals. SAPI voice registration stays
in the Windows registry because it is part of OS integration. A write error
is reported instead of silently choosing another configuration location.

All 104 bundled variants are listed under espeak-data\voices\!v. Voice names
can include a variant, for example pl+f3. The catalog comes from eSpeak NG 1.52.0;
the synthesis core remains the maintained classic eSpeak 1.44.05.
The r33 dictionary update corrects kwadratowy in Polish square-bracket names
and improves separation in existing multiword character and symbol names,
including u zamknięte. Ordinary text spacing and engine behavior are unchanged.
The earlier r32 dictionary update restored the user-selected BOY pronunciations
for numeric 30, 40 and 200, including these components in larger numbers.
Written trzydzieści, czterdzieści and dwieście retain their existing Polish ć;
digits and written words intentionally differ. Numeric 300 and trzysta are
unchanged. Primary stress is not moved.
The standard reductions in pięćdziesiąt, sześćdziesiąt, dziewięćdziesiąt and
their families remain as in BOY. The careful pierwsz- family retains f.
The fuller sześćset/600 pronunciation retains ć as an explicit user preference,
not a claim of conformity with the standard. Tarzan and kolaż are unchanged.
Existing engine, Sonic and Vario functionality is preserved in this release.

Command-line help: docs\commands.html. Source and license: License.txt (GPLv3).

Polski
------
Ta edycja zawiera natywny silnik SAPI 5 32-bit (x86) oraz syntezator konsolowy
w katalogu command_line. Wersje 32-bit (x86) i 64-bit (x64) mogą być zainstalowane
jednocześnie; aplikacja SAPI korzysta z głosów zgodnych ze swoją architekturą.

Opcjonalne Vario jest domyślnie zaznaczone w instalatorze i dostępne w grupie
eSpeak w menu Start. Zarządza językami SAPI, wariantami i modulacją pojedynczych
głosów bez reinstalacji syntezatora. Wymaga .NET Desktop Runtime 10 x86,
którego nie dołączono do instalatora. Przy jego braku standardowy host .NET
proponuje pobranie. Sam silnik mowy nie potrzebuje .NET. Zmiana rejestracji
głosów wymaga uprawnień administratora. Jeśli pominięto Vario, można dodać je
przez ponowne uruchomienie instalatora.

Rozwiń język, aby wybrać pojedyncze głosy, lub zaznacz język, aby wybrać wszystkie.
Częściowy wybór jest oznaczony stanem pośrednim. Delete pyta przed usunięciem
bieżącego zainstalowanego głosu, Shift+Delete pomija pytanie, a Usuń zaznaczone
zawsze wymaga potwierdzenia. Zastosuj zapisuje zmiany głosów i prędkości.
Modulacja oznacza zmienność wysokości mowy, a nie podstawową wysokość głosu.

Sonic jest początkowo wyłączony przy braku zapisanego wyboru INI lub starszych
ustawień. Wcześniejsze włączenie lub wyłączenie pozostaje zachowane. Dodane
później głosy korzystają z zapisanego ustawienia instalacji. Zaznacz rozszerzony
zakres szybkości, aby użyć wybranego trybu Sonica.
Tryby prędkości: płynny (początkowo wybrany), jak w NVDA x3 oraz dotychczasowe
przyspieszanie górnej części skali. Tryb płynny obejmuje 80-1350 słów na minutę:
do 300 pracuje natywny silnik, wyżej Sonic stopniowo skraca dźwięk przy stałej
artykulacji silnika. Dotychczasowe zapisane ustawienia pozostają zachowane.
Wyłączenie rozszerzonego zakresu przywraca zwykłe sterowanie prędkością eSpeak.
Po zmianie może być potrzebne ponowne uruchomienie aplikacji używającej SAPI.

Alt lub F 10 otwiera Ustawienia: motyw jasny/ciemny, język systemowy/angielski/
polski oraz podpowiedzi. Opcja systemowa wybiera polski przy polskim interfejsie
Windows, a angielski przy innych. Wyłączenie podpowiedzi nie usuwa etykiet,
stanów ani błędów. Zmiana wyglądu zachowuje oczekujące zmiany i stan drzewek.

Własne ustawienia zapisują się atomowo w vario.ini obok Vario.exe i
espeak_sapi.dll, bez zapisu awaryjnego w AppData. Dawne ustawienia prędkości
z rejestru są przenoszone do pliku bez kasowania oryginałów. Rejestracja głosów
SAPI pozostaje w rejestrze Windows jako integracja systemowa. Brak możliwości
zapisu powoduje komunikat, a nie cichą zmianę lokalizacji konfiguracji.

Katalog espeak-data\voices\!v zawiera 104 warianty. Wariant można dopisać do
nazwy głosu, np. pl+f3. Zestaw pochodzi z eSpeak NG 1.52.0, ale sam silnik
pozostaje rozwijaną wersją klasycznego eSpeak 1.44.05.
Słownik r33 poprawia kwadratowy w polskich nazwach nawiasów kwadratowych oraz
rozdzielenie słów w istniejących wielowyrazowych nazwach liter i symboli,
w tym u zamknięte. Odstępy w zwykłym tekście i działanie silnika są bez zmian.
Wcześniejsza aktualizacja słownika r32 przywróciła
wybrane przez użytkownika starsze brzmienie z BOY dla cyfr 30, 40 i 200,
także jako składników większych liczb. Słowa trzydzieści, czterdzieści i dwieście
zachowują dotychczasowe polskie ć: cyfry i słowa celowo brzmią inaczej.
Liczba 300 i słowo trzysta pozostają bez zmian. Nie przesunięto głównego akcentu.
Uproszczenia w pięćdziesiąt, sześćdziesiąt, dziewięćdziesiąt i ich rodzinach
pozostają takie jak w BOY. Staranna wymowa rodziny pierwsz- zachowuje f.
Pełniejsza wymowa sześćset/600 zachowuje ć zgodnie z wyraźną preferencją
użytkownika, a nie jako deklarację zgodności z normą. Tarzan i kolaż są bez zmian.
Wydanie zachowuje dotychczasowe funkcje silnika, Sonica i Vario.

Pomoc konsolowa: docs\commands.html. Licencja: License.txt (GPLv3).
