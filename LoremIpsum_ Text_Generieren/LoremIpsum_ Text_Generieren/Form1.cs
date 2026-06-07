using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoremIpsum__Text_Generieren
{
    public partial class Form1 : Form
    {
        // Array mit Lorem Ipsum Wörtern
        private static string[] loremIpsumWords = {
            "Lorem", "ipsum", "dolor", "sit", "amet", "consectetur", "adipiscing", "elit",
            "sed", "do", "eiusmod", "tempor", "incididunt", "ut", "labore", "et", "dolore",
            "magna", "aliqua", "Ut", "enim", "ad", "minim", "veniam", "quis", "nostrud", "exercitation",
            "ullamco", "laboris", "nisi", "ut", "aliquip", "ex", "ea", "commodo", "consequat",
            "Duis", "aute", "irure", "dolor", "in", "reprehenderit", "in", "voluptate", "velit",
            "esse", "cillum", "dolore", "eu", "fugiat", "nulla", "pariatur", "Excepteur", "sint",
            "occaecat", "cupidatat", "non", "proident", "sunt", "in", "culpa", "qui", "officia",
            "deserunt", "mollit", "anim", "id", "est", "laborum"
        };


        public Form1()
        {
            InitializeComponent();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            // Abrufen der Benutzereingabe für die Anzahl und den Typ (Wörter, Absätze, Zeichen)
            int count = (int)numCount.Value;
            string type = cmbType.SelectedItem.ToString();
            // Generieren des Lorem Ipsum Texts basierend auf dem ausgewählten Typ
            if (type == "Wörter")
                GenerateLoremIpsumWords(count);
            else if (type == "Absätze")
                GenerateLoremIpsumParagraphs(count);
            else if (type == "Zeichen")
                GenerateLoremIpsumCharacters(count);
            // CheckBox "chkSaveToFile" überprüfen, um zu sehen, ob der Benutzer die Option zum Speichern aktiviert hat.
            if (chkSaveToFile.Checked)
            {
                SaveTextToFile(txtGeneratedText.Text);
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            // Der generierte Text wird in die Zwischenablage kopiert.
            Clipboard.SetText(txtGeneratedText.Text);
            MessageBox.Show("Der generierte Text wurde in die Zwischenablage kopiert.",
                            "Text kopiert",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }
        private void GenerateLoremIpsumWords(int count)
        {
            // StringBuilder zum Speichern des generierten Textes initialisieren
            StringBuilder generatedText = new StringBuilder();
            // Zufallsgenerator initialisieren
            Random random = new Random();
            // Eine Schleife, um 'count' Anzahl von Wörtern zu generieren
            for (int i = 0; i < count; i++)
            {
                // Eine zufällige Indexnummer zwischen 0 und der Länge des Arrays loremIpsumWords wählen
                int randomIndex = random.Next(loremIpsumWords.Length);
                // Das zufällig ausgewählte Wort dem generierten Text hinzufügen, gefolgt von einem Leerzeichen
                generatedText.Append(loremIpsumWords[randomIndex]).Append(" ");
            }
            // Den generierten Text im Textfeld txtGeneratedText anzeigen
            txtGeneratedText.Text = generatedText.ToString();
        }
        private void GenerateLoremIpsumParagraphs(int count)
        {
            StringBuilder generatedText = new StringBuilder();
            Random random = new Random();

            for (int i = 0; i < count; i++)
            {
                int sentencesCount = random.Next(5, 10); // Zufällige Anzahl von Sätzen pro Absatz
                for (int j = 0; j < sentencesCount; j++)
                {
                    int randomIndex = random.Next(loremIpsumWords.Length);
                    generatedText.Append(loremIpsumWords[randomIndex]).Append(" ");
                }
                generatedText.Append(Environment.NewLine).Append(Environment.NewLine);
            }

            txtGeneratedText.Text = generatedText.ToString();
        }

        private void GenerateLoremIpsumCharacters(int count)
        {
            StringBuilder generatedText = new StringBuilder();
            Random random = new Random();

            while (generatedText.Length < count)
            {
                int randomIndex = random.Next(loremIpsumWords.Length);
                string word = loremIpsumWords[randomIndex];
                // if (generatedText.Length + word.Length + 1 <= count)
                // generatedText.Append(word).Append(" ");

                // Prüfen, ob das Hinzufügen des Wortes die maximale Zeichengrenze überschreitet
                if (generatedText.Length + word.Length <= count)
                    generatedText.Append(word);
                else
                    break;
            }

            txtGeneratedText.Text = generatedText.ToString();
        }
        private void SaveTextToFile(string textToSave)
        {
            // Öffne einen SaveFileDialog, damit der Benutzer einen Speicherort für die Textdatei auswählen kann.
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                // Setze das Dateifilter auf Textdateien (*.txt).
                saveFileDialog.Filter = "Textdateien (*.txt)|*.txt";
                // Überprüfe, ob der Benutzer einen Speicherort ausgewählt und den Dialog bestätigt hat(OK - Button).
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Schreibe den generierten Text in die ausgewählte Datei mit UTF-8 Encoding.
                        File.WriteAllText(saveFileDialog.FileName, textToSave, Encoding.UTF8);
                        MessageBox.Show("Der generierte Text wurde erfolgreich in die Datei gespeichert.",
                                        "Text gespeichert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Fehler beim Speichern des Textes in die Datei: " + ex.Message,
                                        "Fehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Füge die verfügbaren Optionen (Wörter, Absätze, Zeichen) zu dem ComboBox-Steuerelement cmbType hinzu.
            cmbType.Items.AddRange(new string[] { "Wörter", "Absätze", "Zeichen" });
            // Setze die Standardauswahl des ComboBox-Steuerelements cmbType auf "Wörter".
            cmbType.SelectedIndex = 0;
        }

    }
}
