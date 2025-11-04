using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace KuferBabci
{
    public partial class MainWindow : Window
    {
        private List<string> wordList;   // Lista słów, z których losujemy
        private List<string> sequence;   // Sekwencja słów do zapamiętania
        private Random random;           // Generator losowych liczb
        private int score;               // Wynik gracza

        public MainWindow()
        {
            InitializeComponent();
            random = new Random();
            sequence = new List<string>();
            score = 0;

            // Zdefiniowanie słów w tablicy
            wordList = new List<string>
{
    "jabłko", "kot", "pies", "krzesło", "stół", "okno", "drzwi", "lampa", "szafa", "książka",
    "telewizor", "samochód", "rower", "telefon", "komputer", "kubek", "talerz", "widelec", "nóż", "łyżka",
    "kwiat", "ogród", "trawa", "las", "góra", "morze", "rzeka", "jezioro", "plaża", "piasek",
    "but", "spodnie", "koszula", "sweter", "czapka", "rękawiczki", "kurtka", "płaszcz", "skarpeta", "sukienka",
    "dziecko", "mama", "tata", "babcia", "dziadek", "siostra", "brat", "ciocia", "wujek", "kuzyn",
    "dom", "blok", "ulica", "miasto", "wieś", "szkoła", "praca", "sklep", "kościół", "szpital",
    "jabłko", "banan", "pomarańcza", "cytryna", "gruszka", "śliwka", "truskawka", "malina", "borówka", "wiśnia",
    "marchewka", "ziemniak", "pomidor", "ogórek", "kapusta", "sałata", "cebula", "czosnek", "papryka", "brokuł",
    "piesek", "kotek", "ptak", "ryba", "żaba", "konik", "mysz", "zając", "niedźwiedź", "słoń",
    "lew", "tygrys", "małpa", "wilk", "lis", "koń", "owca", "krowa", "świnia", "koza",
    "samolot", "statek", "pociąg", "autobus", "tramwaj", "motor", "hulajnoga", "rakieta", "traktor", "taksówka",
    "księżyc", "słońce", "gwiazda", "chmura", "deszcz", "śnieg", "wiatr", "burza", "tęcza", "grzmot",
    "zegar", "obraz", "lustro", "okulary", "zegarek", "biurko", "kran", "łóżko", "poduszka", "kołdra",
    "noc", "dzień", "ranek", "wieczór", "poniedziałek", "wtorek", "środa", "czwartek", "piątek", "sobota",
    "niedziela", "zima", "wiosna", "lato", "jesień", "sierpień", "wrzesień", "październik", "listopad", "grudzień",
    "styczeń", "luty", "marzec", "kwiecień", "maj", "czerwiec", "lipiec", "sierpień", "wrzesień", "październik",
    "noga", "ręka", "głowa", "ucho", "nos", "oko", "usta", "palec", "kolano", "ramię",
    "serce", "mózg", "żołądek", "plecy", "szyja", "włosy", "język", "brzuch", "paznokieć", "pięta",
    "papier", "długopis", "ołówek", "zeszyt", "książka", "notatnik", "gumka", "linijka", "piórnik", "plecak",
    "biuro", "szkoła", "klasa", "tablica", "krzesło", "nauczyciel", "uczeń", "lekcja", "zegar", "plan",
    "program", "film", "muzyka", "piosenka", "gitara", "fortepian", "perkusja", "trąbka", "flet", "skrzypce",
    "sport", "piłka", "bramka", "gol", "mecz", "boisko", "koszykówka", "siatkówka", "tenis", "bieg",
    "księga", "historia", "przygoda", "podróż", "świat", "planeta", "kosmos", "galaktyka", "kometa", "asteroida",
    "robot", "sztuczna", "inteligencja", "komputer", "program", "internet", "hasło", "login", "strona", "plik",
    "dzień", "noc", "chwila", "rok", "godzina", "minuta", "sekunda", "czas", "wiek", "era",
    "kotlet", "zupa", "kanapka", "ser", "chleb", "masło", "mleko", "woda", "herbata", "kawa",
    "cukier", "sól", "pieprz", "miód", "dżem", "jajko", "sernik", "ciasto", "tort", "ciasteczko",
    "morze", "jezioro", "góra", "las", "łąka", "pole", "droga", "most", "rzeka", "wyspa",
    "zamek", "pałac", "wieża", "most", "targ", "rynek", "fontanna", "pomnik", "ulica", "skrzyżowanie",
    "dziecko", "kobieta", "mężczyzna", "nauczyciel", "lekarz", "policjant", "żołnierz", "strażak", "kelner", "kucharz",
    "aktor", "muzyk", "malarz", "pisarz", "student", "uczeń", "sportowiec", "architekt", "inżynier", "mechanik",
    "pociąg", "tramwaj", "autobus", "samolot", "rower", "motor", "hulajnoga", "prom", "rakieta", "auto"
};
        }

        private void OnDrawWordClick(object sender, RoutedEventArgs e)
        {
            if (wordList.Count > 0)
            {
                // Losowanie słowa
                int index = random.Next(wordList.Count);
                string drawnWord = wordList[index];

                // Dodanie słowa do sekwencji
                sequence.Add(drawnWord);

                // Wyświetlanie nowego słowa
                currentWordText.Text = drawnWord;
                wordList.RemoveAt(index); // Usuwanie słowa, żeby się nie powtarzało
            }
            else
            {
                MessageBox.Show("Brak słów do losowania!");
            }
        }

        private void OnCheckAnswerClick(object sender, RoutedEventArgs e)
        {
            string userInput = inputTextBox.Text.Trim();
            string correctSequence = string.Join(" ", sequence);

            if (userInput == correctSequence)
            {
                score++;
                MessageBox.Show($"Brawo! Poprawna odpowiedź. Twój wynik: {score}");
                inputTextBox.Clear();
            }
            else
            {
                MessageBox.Show($"Błąd! Poprawna odpowiedź to: {correctSequence}");
                score = 0;
                inputTextBox.Clear();
            }
        }

        private void OnRestartClick(object sender, RoutedEventArgs e)
        {

            sequence.Clear();
            wordList = new List<string>
{
    "jabłko", "kot", "pies", "krzesło", "stół", "okno", "drzwi", "lampa", "szafa", "książka",
    "telewizor", "samochód", "rower", "telefon", "komputer", "kubek", "talerz", "widelec", "nóż", "łyżka",
    "kwiat", "ogród", "trawa", "las", "góra", "morze", "rzeka", "jezioro", "plaża", "piasek",
    "but", "spodnie", "koszula", "sweter", "czapka", "rękawiczki", "kurtka", "płaszcz", "skarpeta", "sukienka",
    "dziecko", "mama", "tata", "babcia", "dziadek", "siostra", "brat", "ciocia", "wujek", "kuzyn",
    "dom", "blok", "ulica", "miasto", "wieś", "szkoła", "praca", "sklep", "kościół", "szpital",
    "jabłko", "banan", "pomarańcza", "cytryna", "gruszka", "śliwka", "truskawka", "malina", "borówka", "wiśnia",
    "marchewka", "ziemniak", "pomidor", "ogórek", "kapusta", "sałata", "cebula", "czosnek", "papryka", "brokuł",
    "piesek", "kotek", "ptak", "ryba", "żaba", "konik", "mysz", "zając", "niedźwiedź", "słoń",
    "lew", "tygrys", "małpa", "wilk", "lis", "koń", "owca", "krowa", "świnia", "koza",
    "samolot", "statek", "pociąg", "autobus", "tramwaj", "motor", "hulajnoga", "rakieta", "traktor", "taksówka",
    "księżyc", "słońce", "gwiazda", "chmura", "deszcz", "śnieg", "wiatr", "burza", "tęcza", "grzmot",
    "zegar", "obraz", "lustro", "okulary", "zegarek", "biurko", "kran", "łóżko", "poduszka", "kołdra",
    "noc", "dzień", "ranek", "wieczór", "poniedziałek", "wtorek", "środa", "czwartek", "piątek", "sobota",
    "niedziela", "zima", "wiosna", "lato", "jesień", "sierpień", "wrzesień", "październik", "listopad", "grudzień",
    "styczeń", "luty", "marzec", "kwiecień", "maj", "czerwiec", "lipiec", "sierpień", "wrzesień", "październik",
    "noga", "ręka", "głowa", "ucho", "nos", "oko", "usta", "palec", "kolano", "ramię",
    "serce", "mózg", "żołądek", "plecy", "szyja", "włosy", "język", "brzuch", "paznokieć", "pięta",
    "papier", "długopis", "ołówek", "zeszyt", "książka", "notatnik", "gumka", "linijka", "piórnik", "plecak",
    "biuro", "szkoła", "klasa", "tablica", "krzesło", "nauczyciel", "uczeń", "lekcja", "zegar", "plan",
    "program", "film", "muzyka", "piosenka", "gitara", "fortepian", "perkusja", "trąbka", "flet", "skrzypce",
    "sport", "piłka", "bramka", "gol", "mecz", "boisko", "koszykówka", "siatkówka", "tenis", "bieg",
    "księga", "historia", "przygoda", "podróż", "świat", "planeta", "kosmos", "galaktyka", "kometa", "asteroida",
    "robot", "sztuczna", "inteligencja", "komputer", "program", "internet", "hasło", "login", "strona", "plik",
    "dzień", "noc", "chwila", "rok", "godzina", "minuta", "sekunda", "czas", "wiek", "era",
    "kotlet", "zupa", "kanapka", "ser", "chleb", "masło", "mleko", "woda", "herbata", "kawa",
    "cukier", "sól", "pieprz", "miód", "dżem", "jajko", "sernik", "ciasto", "tort", "ciasteczko",
    "morze", "jezioro", "góra", "las", "łąka", "pole", "droga", "most", "rzeka", "wyspa",
    "zamek", "pałac", "wieża", "most", "targ", "rynek", "fontanna", "pomnik", "ulica", "skrzyżowanie",
    "dziecko", "kobieta", "mężczyzna", "nauczyciel", "lekarz", "policjant", "żołnierz", "strażak", "kelner", "kucharz",
    "aktor", "muzyk", "malarz", "pisarz", "student", "uczeń", "sportowiec", "architekt", "inżynier", "mechanik",
    "pociąg", "tramwaj", "autobus", "samolot", "rower", "motor", "hulajnoga", "prom", "rakieta", "auto"
};
            score = 0;
            inputTextBox.Clear();
            currentWordText.Text = "Tu pojawi się słowo";
        }
    }
}
