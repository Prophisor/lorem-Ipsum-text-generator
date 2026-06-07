# Lorem Ipsum Text Generator

Eine Windows Forms Anwendung zur Generierung von Lorem Ipsum Placeholder-Text für verschiedene Zwecke.

## Projektbeschreibung

Dieses Projekt ist ein Desktop-Programm, das automatisch Lorem Ipsum Text in verschiedenen Formaten generiert. Es wurde mit C# und Windows Forms entwickelt und ermöglicht es Benutzern, schnell und einfach Placeholder-Text zu erstellen.

## Funktionalität

Die Anwendung bietet folgende Features:

- **Wort-Generierung**: Generieren Sie eine beliebige Anzahl von Lorem Ipsum Wörtern
- **Absatz-Generierung**: Erstellen Sie mehrere Lorem Ipsum Absätze mit zufälliger Satzanzahl (5-10 Sätze pro Absatz)
- **Zeichen-Generierung**: Generieren Sie Text mit einer spezifischen Zeichenanzahl
- **In Zwischenablage kopieren**: Schnelles Kopieren des generierten Textes mit einem Klick
- **Speichern in Datei**: Optional den generierten Text direkt in eine .txt-Datei speichern

## Technische Details

- **Sprache**: C#
- **Framework**: .NET Framework 4.7.2
- **UI-Framework**: Windows Forms
- **Zielplattform**: Windows Desktop

## Systemanforderungen

- Windows-Betriebssystem
- .NET Framework 4.7.2 oder höher

## Installation & Verwendung

1. Klonen Sie das Repository oder laden Sie die Dateien herunter
2. Öffnen Sie `LoremIpsum_ Text_Generieren.sln` in Visual Studio
3. Kompilieren Sie das Projekt (F6 oder Build → Build Solution)
4. Starten Sie die Anwendung (F5 oder Debug → Start Debugging)

## Benutzerhandbuch

1. **Menge eingeben**: Geben Sie die gewünschte Anzahl ein (Anzahl der Wörter/Absätze/Zeichen)
2. **Typ wählen**: Wählen Sie aus dem Dropdown-Menü:
   - **Wörter**: Generiert eine Liste von Wörtern
   - **Absätze**: Generiert mehrere Absätze
   - **Zeichen**: Generiert Text bis zur angegebenen Zeichenanzahl
3. **Generieren**: Klicken Sie auf "Generieren", um den Text zu erstellen
4. **Optional - Speichern**: Aktivieren Sie "In Datei speichern", um den Text automatisch zu speichern
5. **Kopieren**: Klicken Sie auf "Kopieren", um den Text in die Zwischenablage zu kopieren

## Projektstruktur

```
LoremIpsum_ Text_Generieren/
├── App.config                          # Anwendungskonfiguration
├── Program.cs                          # Einstiegspunkt der Anwendung
├── Form1.cs                            # Hauptformular (Logik)
├── Form1.Designer.cs                   # Formular-Designer (UI-Elemente)
├── Form1.resx                          # Formular-Ressourcen
└── Properties/
	├── AssemblyInfo.cs                 # Assemblyinformationen
	├── Resources.resx                  # Projektressourcen
	├── Settings.settings               # Anwendungseinstellungen
```

## Komponenten

### Form1.cs

Die Hauptklasse der Anwendung mit folgenden Methoden:

- `btnGenerate_Click()`: Verarbeitet den Klick auf die "Generieren"-Schaltfläche
- `btnCopy_Click()`: Kopiert den generierten Text in die Zwischenablage
- `GenerateLoremIpsumWords()`: Generiert zufällige Wörter
- `GenerateLoremIpsumParagraphs()`: Generiert Absätze
- `GenerateLoremIpsumCharacters()`: Generiert Text mit spezifischer Zeichenlänge
- `SaveTextToFile()`: Speichert den Text in einer .txt-Datei
- `Form1_Load()`: Initialisiert die Dropdown-Optionen beim Programmstart

## Lorem Ipsum Wort-Pool

Die Anwendung verwendet einen vordefinierenden Pool von 64 Lorem Ipsum Wörtern, um realistischen Placeholder-Text zu generieren.

## Kontakt & Support

Für Fragen oder Support kontaktieren Sie bitte den Entwickler des Projekts.

---

**Version**: 1.0  
**Letztes Update**: 2024
