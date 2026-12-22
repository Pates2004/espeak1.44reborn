> Current installers are in this checkout's `installfiles`. Build and useful diagnostic files are in `D:\work\Workspace\espeak1.44reborn`; audits in `D:\work\Forme\espeak1.44reborn`, previous builds in `D:\work\Snapshots\espeak1.44reborn`, and disposable files in `D:\work\Trash\espeak1.44reborn`. Scripts resolve these category paths automatically. Use `C:\work` only if drive D: does not exist.

# Mespeak for Windows (32-bit SAPI 5)

This repository is the 32-bit Windows companion to the native 64-bit
eSpeak r40 project:

<https://github.com/Pates2004/espeak-1.44.05-x64>

It keeps the same eSpeak 1.44.05 speech engine, Polish dictionary and rule
updates, while providing a native Win32 build for compatibility with 32-bit
applications and SAPI clients.  The `r40` label follows the 64-bit baseline;
this repository is the matching 32-bit build rather than a separate language
or engine revision.

## Release r57 / Wydanie r57

Both Polish dictionaries restore the earlier pronunciation of the neutral word family.

Oba polskie słowniki przywracają wcześniejszą wymowę rodziny neutral.

## Release r56 / Wydanie r56

Both Polish dictionaries pronounce separate vowels in
words such as laurka, neutralny, naumyślnie and niezaufany.

Oba polskie słowniki rozdzielają samogłoski w słowach takich jak
laurka, neutralny, naumyślnie i niezaufany.

## Release r55 / Wydanie r55

Both Polish dictionaries pronounce separate a and u in words such
as hydraulik, hydraulika and hydrauliczny.

Oba polskie słowniki rozdzielają a i u w słowach takich jak
hydraulik, hydraulika i hydrauliczny.

## Release r54 / Wydanie r54

Both Polish dictionaries pronounce separate e and u in forms such
as kreuje, kreująca and wykreuje.

Oba polskie słowniki rozdzielają e i u w formach takich jak
kreuje, kreująca i wykreuje.

## Release r53 / Wydanie r53

Both Polish dictionaries pronounce separate a and u in nauszny,
nauszne, nausznik and related forms.

Oba polskie słowniki rozdzielają a i u w wyrazach nauszny,
nauszne, nausznik i ich odmianach.

## Release r52 / Wydanie r52

In the optional Polish dictionary, microSD and miniSD use a spoken
prefix followed by letter names for the SD designation.

W opcjonalnym polskim słowniku microSD i miniSD mają wymowę
„mikro es de” i „mini es de”. W [bieżącym mydict](mydict/README.pl.md) „micro” brzmi jak samodzielnie wpisane „micro” w polskim głosie. Pozostałe oznaczenia kart z tymi
przedrostkami używają tej samej zasady.

## Release r51 / Wydanie r51

The optional Polish dictionary spells SD capacity and card size
abbreviations such as SDHC, microSDXC and miniSD letter by letter.

Opcjonalny słownik polski literuje oznaczenia pojemności i rozmiarów
kart SD, m.in. SDHC, microSDXC i miniSD.

## Release r50 / Wydanie r50

Both Polish dictionaries pronounce separate a and u vowels in words starting
with Paulin regardless of their ending or capitalization. The optional
dictionary spells additional technical abbreviations letter by letter.

Oba polskie słowniki czytają osobne a i u w wyrazach rozpoczynających się
od Paulin, niezależnie od końcówki i wielkości liter. Słownik alternatywny
literuje dodatkowe skróty techniczne.

## Release r49 / Wydanie r49

In Paulin, Paulina, Paulinka and their inflections, a and u are
separate vowels regardless of capitalization.

W wyrazach Paulin, Paulina, Paulinka i ich odmianach a i u są osobnymi
samogłoskami niezależnie od wielkości liter.

## Release r48 / Wydanie r48

Written ll is pronounced as two l sounds in “paullinia” and its forms.

Zapis ll w „paullinia” i jego odmianie jest czytany jako dwa l.

## Release r47 / Wydanie r47

Both Polish dictionaries pronounce the plant name “paulinia”, including
the spelling “paullinia” and its inflection, with one l.

Oba polskie słowniki czytają nazwę rośliny „paulinia” z jednym l, także
w zapisie „paullinia” i jego odmianie.

## Release r46 / Wydanie r46

Both Polish dictionaries retain the nasal consonant in words such as
“przeciętna” and “pamiętna”. SATA is spoken as a word.

Oba polskie słowniki zachowują nosowe „n” w wyrazach takich jak
„przeciętna” i „pamiętna”. SATA jest czytane jako słowo.

## Release r45 / Wydanie r45

All three additional pauses in Vario range from 0 to 1000 ms in steps of
10 ms. The default is 0 ms for each setting.

Wszystkie trzy dodatkowe przerwy w Vario mają zakres 0–1000 ms, krok 10 ms
i domyślną wartość 0 ms.

## Release r44 / Wydanie r44

Vario adjusts additional gaps between words (0–300 ms), phrases (0–500 ms)
and sentences (0–1000 ms). All controls use 10 ms steps and default to 0 ms.
The native engine still provides the usual speech rhythm at these defaults.
Sonic processes the added silence together with the rest of the generated audio.

W Vario można ustawić dodatkowe przerwy między słowami (0–300 ms), po frazie
(0–500 ms) i po zdaniu (0–1000 ms). Każde ustawienie ma krok 10 ms i domyślną
wartość 0 ms. Przy tych wartościach obowiązuje naturalny rytm silnika. Sonic
przetwarza dodatkową ciszę razem z pozostałym dźwiękiem.

## Release r43 / Wydanie r43

Mespeak uses one installation per architecture. It defaults to a folder named
**Mespeak** and updates an installed r42 in its existing folder. SAPI voice names
use the voice code, for example **Mespeak pl+f2**. The installer and program
details report the release number. The separate eSpeak installation keeps its
own registration.

Mespeak aktualizuje jedną instalację dla każdej architektury. Domyślny folder
to **Mespeak**, a aktualizacja r42 używa folderu istniejącej instalacji. Nazwy
głosów SAPI przyjmują postać **Mespeak pl+f2**. Numer wydania podaje instalator
i informacje o programie. Osobna instalacja eSpeak zachowuje własną rejestrację.

## Release r42 / Wydanie r42

Mespeak r42 can be installed alongside older eSpeak and Mespeak releases. SAPI
shows independent names such as **Mespeak r42 - PL**. This release's Vario
manages r42 voices. Reinstalling r42 updates its existing installation.

Mespeak r42 można zainstalować obok starszych wydań eSpeak i Mespeak. Na liście
SAPI głosy mają osobne nazwy, np. **Mespeak r42 - PL**. Vario z tego wydania
zarządza głosami r42. Ponowna instalacja r42 aktualizuje istniejącą instalację
tego wydania.

## Release r41 / Wydanie r41

Mespeak is the new Windows display name. Installing over the previous release keeps the SAPI voice identifiers, modulation and Vario settings. Vario has a speed multiplier from ×1 to ×10, with ×3 as the default. ×1 uses the ordinary range.

Mespeak to nowa nazwa wersji Windows. Aktualizacja zachowuje identyfikatory głosów SAPI, modulację i ustawienia Vario. Mnożnik można ustawić od ×1 do ×10. Domyślne ×3 zachowuje skalę poprzedniego wydania. ×1 przywraca zwykły zakres.

Polish speech / Wymowa polska: psychiatr… uses a glide in both dictionaries. The standard dictionary reads via as one word. Mydict spells via and selected technical acronyms letter by letter.

## Release r40 / Wydanie r40

The Polish dictionary corrects stress in nouns such as `sataniście`,
`pianiście` and `soliście`, without treating them as past-tense verbs.
The default dictionary keeps careful verb stress; the complete alternative
dictionary in [mydict](mydict/README.md) adds the agreed colloquial penultimate
stress for past and conditional forms. Both include genuine pronunciation fixes.
The two existing number styles are retained. Speech controls and Vario behavior
are unchanged.

Polski słownik poprawia akcent rzeczowników takich jak „sataniście”,
„pianiście” i „soliście”, bez traktowania ich jak czasowników w czasie przeszłym.
Domyślny słownik zachowuje staranny akcent czasowników; pełny słownik alternatywny
w [mydict](mydict/README.pl.md) dodaje uzgodniony potoczny akcent przedostatni
form przeszłych i przypuszczających. Oba zawierają poprawki rzeczywistych błędów.
Zachowano dwa dotychczasowe warianty liczb. Sterowanie mową i działanie Vario
pozostają bez zmian.

## Release r39 / Wydanie r39

Opening or cancelling the installer leaves registered voices intact. Upgrades
retain selected voices, their SAPI token IDs and per-voice modulation; a handled
registration failure restores the previous owned entries. Vario also keeps the
IDs of surviving voices when another voice is removed or the list is reordered.
SAPI rate and volume changes now affect the current utterance, including Sonic
modes, while Stop discards buffered speech. Sonic defaults and dictionaries
are unchanged.
With extended range disabled, unchanged speech stays native; a rate change
during speech can still use Sonic to retime that utterance within the ordinary
range. This does not turn on the saved extended-range checkbox.

Otwarcie lub anulowanie instalatora nie usuwa zarejestrowanych głosów.
Aktualizacja zachowuje wybór głosów, ich identyfikatory SAPI i modulację;
obsługiwany błąd rejestracji przywraca poprzednie własne wpisy. Vario zachowuje
też identyfikatory pozostałych głosów po usunięciu innego głosu lub zmianie
kolejności. Zmiany szybkości i głośności SAPI działają w bieżącej wypowiedzi,
także z Sonikiem; Stop odrzuca buforowaną mowę. Domyślne ustawienia Sonica
i słowniki pozostają bez zmian.
Przy wyłączonym rozszerzonym zakresie niezmieniana mowa pozostaje natywna;
zmiana szybkości w trakcie wypowiedzi może użyć Sonica do jej przeliczenia
w zwykłym zakresie. Nie włącza to zapisanego pola rozszerzonego zakresu.

Static speech retains the previous PCM at unchanged audible gain. Live volume
uses the initial native render: increasing a low initial gain may magnify its
16-bit rounding or clipping. Initially muted speech renders internally before
muting so it can be unmuted; its silent duration can differ slightly from r38.

Przy niezmienianej słyszalnej głośności zachowano dotychczasowy PCM. Regulacja
w trakcie mowy korzysta z początkowego renderowania: zwiększenie małej
głośności może uwydatnić zaokrąglenia 16-bitowe lub przesterowanie. Początkowe
wyciszenie następuje na wyjściu, aby dało się później włączyć dźwięk; długość
tej ciszy może minimalnie różnić się od r38.

## Release r38 / Wydanie r38

Vario blocks Apply until the installation has loaded successfully. It prepares
the INI before changing SAPI voices and restores its previous registry entries
when a recoverable save fails. Conflicting edits from another Vario instance
in the same Windows session require a reload. Voice gender metadata now follows
the installed voice/variant definitions. The Windows CLI writes binary WAV to
`--stdout`, preserving PCM bytes in pipes. Sonic remains off for fresh settings.

Vario blokuje Zastosuj do poprawnego odczytu instalacji. Przygotowuje INI przed
zmianą głosów SAPI i przywraca poprzednie własne wpisy rejestru po obsługiwalnym
błędzie zapisu. Konflikt z inną instancją Vario w tej samej sesji Windows wymaga
odświeżenia. Płeć głosu pochodzi z definicji głosu/wariantu. Windowsowe `--stdout`
zapisuje binarny WAV bez zniekształcania bajtów PCM. Sonic w nowych ustawieniach
pozostaje wyłączony.

The default Polish dictionary corrects the soft affricate in numeric 30/40/200,
uses mo-NI-ka and careful stress in MU-zyka/MI-nimum and the reviewed noun
group. The complete alternative [mydict](mydict/README.md) retains the previous
number sound and regular penultimate stress, such as mu-ZY-ka/mi-NI-mum.
20 and 300 remain unchanged. Both accepted kolaż preferences are documented
there. Installers use the default; no separate engine is needed.

Domyślny polski słownik poprawia miękką afrykatę w liczbach 30/40/200, używa
mo-NI-ka i akcentu wzorcowego w MU-zyka/MI-nimum oraz omawianej grupie
rzeczowników. Pełny alternatywny [mydict](mydict/README.pl.md) zachowuje starsze
brzmienie liczb i regularny akcent przedostatni, np. mu-ZY-ka/mi-NI-mum.
20 i 300 pozostają bez zmian. Instrukcja opisuje też dwa zaakceptowane warianty
akcentu kolażu. Instalator używa wersji domyślnej, bez osobnego silnika.

## Release r37 / Wydanie r37

Vario announces real checkbox state changes for both the speed checkbox and
three-state voice trees. Native tree navigation, localized root labels and optional
hints are retained. Sonic is now off for fresh settings; existing saved choices
and legacy settings are preserved. The selected speed mode remains available.
In Polish punctuation, ASCII `-` is named "minus". Bracket names are unchanged.

Vario udostępnia czytnikom ekranu rzeczywiste zmiany zaznaczenia pola szybkości
oraz trójstanowych drzew głosów. Zachowano zwykłą nawigację drzewa, tłumaczone
etykiety i opcjonalne podpowiedzi. Sonic jest domyślnie wyłączony przy nowych
ustawieniach; zapisane wybory i starsze ustawienia pozostają zachowane. Wybrany
tryb szybkości pozostaje dostępny. Znak ASCII `-` ma nazwę „minus”; nawiasów
nie zmieniono.

## Release r36 / Wydanie r36

This dictionary correction uses separate hard `z` and `i` in `ziścić`, `ziszcz-`
and their inflections, including forms beginning with `nie-`. WSJP records
`ziścić` as [z-iścić] and `ziszczać się` as [z-iszczać się]. The soft-`ź`
exception introduced for `nieziszcz-` in r35 was incorrect and has been removed.
The sing-family correction, earlier approved pronunciations, Vario and synthesis
settings remain in place.

Wydanie słownikowe przywraca osobne, twarde `z` i samogłoskę `i` w rodzinie
`ziścić`/`ziszcz-`, również w odmianach i formach z `nie-`. WSJP podaje
[z-iścić] oraz [z-iszczać się]. Miękki wyjątek dla `nieziszcz-` dodany w r35
był błędny i został usunięty. Poprawka rodziny `sing-`, wcześniejsze uzgodnione
wymowy, Vario i ustawienia syntezy pozostają zachowane.

Sources / Źródła: [WSJP: ziścić](https://wsjp.pl/haslo/podglad/65243/ziscic),
[WSJP: ziszczać się](https://wsjp.pl/haslo/podglad/43703/ziszczac-sie).

## Release r35 / Wydanie r35 — historical / historyczne

The soft-`ź` claim for `nieziszcz-` below was an incorrect linguistic conclusion,
superseded by r36. Poniższy opis miękkiego `ź` w `nieziszcz-` był błędną oceną
wymowy i został zastąpiony poprawką r36. It is retained here as release history.

The Polish dictionary no longer forces hard `s` in every word beginning with
`sing-`. English-spelled `sing`, `singing` and `singer` now use the requested
soft Polish onset. Polish `singiel` and the `singl-` family retain hard `s`.
Other established Polish hard-onset exceptions remain explicit and bounded.
The `nieziszcz-` family now retains the voiced soft `ź` of `ziszcz-` after `nie-`.
Build output and installer inputs now consistently use the central material
directory; native synthesis, Vario controls and speed modes are unchanged.

Polski słownik nie wymusza już twardego `s` we wszystkich słowach na `sing-`.
`Sing`, `singing` i `singer` mają miękki początek zgodnie z życzeniem użytkownika.
`Singiel` i rodzina `singl-` zachowują twarde `s`. Pozostałe polskie wyjątki mają
osobne, ograniczone reguły. Wyniki kompilacji i dane instalatora korzystają
z centralnego katalogu materiałów; działanie Vario i tryby szybkości są zachowane.
Rodzina `nieziszcz-` zachowuje dźwięczne, miękkie `ź` także po przedrostku `nie-`.

`build/...` in build instructions resolves to `Workspace/build/...` under the
central material directory. Sources and project configuration stay in this checkout.

## Release r34 / Wydanie r34

This maintenance release safely releases shared SAPI/core resources when COM
allows the module to unload, while preserving active voices and supporting later
reinitialization. Voice enumeration and candidate lists grow dynamically, fixing
the old 150-entry overflow without dropping installed languages or variants.
The public C API also supports clean repeated Initialize/Terminate cycles.
Pronunciation data, Vario's interface and speed settings are unchanged.

Wydanie poprawia zwalnianie wspólnych zasobów SAPI i rdzenia po zakończeniu ich
używania oraz ponowną inicjalizację silnika. Dynamiczny katalog głosów usuwa błąd
przepełnienia dawnej tablicy 150 elementów, bez obcinania języków i wariantów.
Słowniki, interfejs Vario i ustawienia szybkości pozostają bez zmian.

The voice-variant collection is synchronized with the 104 variants shipped by
eSpeak NG 1.52.0. The `fast` variant keeps its equivalent classic-eSpeak syntax
so the complete collection loads without parser errors on this engine.

Release r27 restores native Up/Down navigation in Vario and exposes every
language node as one standard checkable tree item, including its selection and
expanded/collapsed state, for NVDA and other UI Automation clients.

Release r28 corrects the Polish `ci` pronunciation in words such as
*druciana*, *bociana*, *starcia* and *tarcia*. The dictionary is identical to
the x64 edition and includes a focused regression check.

Release r29 adds Vario's choice of the original upper-range Sonic boost or
NVDA-style threefold speed across the SAPI rate scale. The NVDA mode is
selected by default, while enabling boost remains a separate choice.

## Local r33 update

User instructions in English and Polish are in
[`platforms/windows/Readme.txt`](platforms/windows/Readme.txt) and
[`Vario/README.md`](platforms/windows/Vario/README.md).

Vario now has an Alt-accessible Settings menu with light/dark themes, an
interface language override (system, English, Polish) and optional usage hints.
System language selects Polish only when the primary Windows UI language is
Polish. Preferences are stored in `vario.ini` beside `Vario.exe`; existing Sonic
settings are migrated from the architecture-specific registry without deleting
that recovery source. SAPI voice registration remains normal Windows integration.

The new smooth speed mode spans 80-1350 WPM. It uses the native engine up to
300 WPM and then holds that articulation while Sonic applies the remaining
compression. Legacy upper-range and NVDA-style modes remain available. Fresh
settings default to smooth; previously saved speed settings are preserved.

The r33 dictionary update corrects `kwadratowy` in Polish square-bracket names
and improves word separation in existing multiword character and symbol names,
including `u zamknięte`. This is a dictionary-only change: ordinary text spacing,
the synthesis engine, Sonic and Vario behavior are not changed.

The earlier r32 dictionary update restored the user-selected pronunciations from
the supplied `BOY` reference for numeric 30, 40 and 200, including those components
in larger numbers. Their written-word equivalents keep the existing Polish
affricate: digits and words intentionally differ. Numeric 300 and `trzysta`
are unchanged. No primary stress markers are moved.

Standard reductions in `pięćdziesiąt`, `sześćdziesiąt`, `dziewięćdziesiąt` and
their derived forms remain unchanged, as in `BOY`. The careful `pierwsz-`
pronunciation retains its `f`, while the fuller `sześćset`/600 articulation with
`ć` remains an explicit user preference, not a claim of standard pronunciation.
The existing `Tarzan` and `kolaż` pronunciation is preserved. This release does
not change engine, Sonic or Vario functionality; the existing features above
remain available.

Vario requires the matching **.NET Desktop Runtime 10** (x64 or x86). It is
framework-dependent and does not include a private runtime. Final local
installers are in `installfiles`; previous builds are kept in `snapshots`.

## Building on Windows

Install Visual Studio Build Tools 2022 with the MSVC x86 toolchain and the
Windows SDK, and .NET 10 SDK for Vario. Inno Setup 6 is required only to create
the installer.

From the repository root run:

```powershell
powershell -ExecutionPolicy Bypass -File platforms\windows\build-x86.ps1
```

The script builds the command-line synthesizer, library, 32-bit SAPI engine
and test application, compiles the Polish dictionary, stages the package and
creates `installfiles\setup_espeak-1.44.05-x86-r33.exe`.

Use `-SkipInstaller` when only the binaries are needed.  `-SkipTests` skips
the optional project smoke checks while retaining the normal compilation and
packaging steps.

Vario is a framework-dependent single-file application and requires .NET
Desktop Runtime 10 x86 on the user's computer, including 64-bit Windows.
The installer does not bundle the runtime. If it is missing, launching Vario
opens the standard Windows .NET app-host download prompt. The native eSpeak
engine works without .NET.

## Installing with the 64-bit build

The x86 and x64 installers use different installer identifiers and SAPI
registry views (`HKLM32` and `HKLM64`).  On 64-bit Windows they are therefore
designed to be installed side by side: the x86 build serves 32-bit clients and
the x64 build serves 64-bit clients.

## License

eSpeak is distributed under the GNU General Public License, version 3.  See
[`License.txt`](License.txt).
