# THE BEST PEXESO (Windows Forms Application)

Interaktivní digitální pexeso s dynamickým generováním herní plochy a robustní logikou postavenou na stavovém automatu. Projekt byl vytvořen v jazyce **C#** s využitím frameworku **Windows Forms**.

## Hlavní funkce
* **Dynamická herní plocha:** Program automaticky generuje a centruje mřížku karet ($6 \times 6$) podle aktuální velikosti okna aplikace.
* **Stavový automat:** Logika hry je striktně řízena pomocí `enum STAV` (`START`, `HRA`, `JEDNA`, `DVA`, `VYHRA`), což zajišťuje stabilitu herního cyklu a předvídatelné chování UI.
* **Systém hodnocení:**
    * Sledování počtu tahů v reálném čase.
    * Indikátor postupu (počet uhodnutých dvojic).
    * Ukládání **nejlepšího dosaženého skóre** v rámci jedné relace.
* **Vizuální zpětná vazba:** Barevné odlišení stavů karet (výběr, shoda, chyba) a postranní panel s indikací již nalezených čísel.
* **Responzivita:** Využití `DoubleBuffered` vykreslování pro eliminaci blikání prvků a automatické maximalizované okno při startu.

## Použité technologie
* **Jazyk:** C# (.NET)
* **UI Framework:** Windows Forms (WinForms)
* **Klíčové koncepty:** Runtime generování ovládacích prvků, Event Handling, algoritmus pro míchání polí (Shuffling), OOP návrh.

## Jak hru spustit
1. Otevřete soubor řešení (`.sln`) v prostředí **Visual Studio**.
2. Zkompilujte a spusťte aplikaci (klávesa **F5**).
3. Na úvodní obrazovce klikněte na tlačítko **START** pro vygenerování nové hry.

## Technické detaily
* **Centralizovaný Event Handling:** Všechna herní tlačítka sdílejí společnou metodu `KLYK`, která vyhodnocuje logiku shody na základě vlastnosti `Tag`.
* **Správa paměti:** Metody pro restart hry korektně uvolňují dynamicky vytvořené prvky z paměti pomocí metody `Dispose()`.
* **Stavy JEDNA a DVA:** Precizní ošetření herní smyčky v momentě, kdy jsou otočeny dvě karty, aby nedocházelo k nechtěným interakcím před vyhodnocením shody.

---
*Projekt vznikl v rámci studia informatiky na **MFF UK**.*
