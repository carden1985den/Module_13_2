char[] delimiters = new[] { ' ', '\n','\r' };

string text = File.ReadAllText("d:\\cdev_Text.txt");
string separateText = new string(text.Where(c => !char.IsPunctuation(c)).ToArray());
string[] splitSeparateText = separateText.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

List<string> listOfAllWords = new List<string>();
SortedSet<string> uniqueWordSet = new SortedSet<string>();
Dictionary<string, int> countWords = new Dictionary<string, int>();

//перебираем массив из всех слов
foreach (string s in splitSeparateText)
{
    if (!string.IsNullOrEmpty(s) && s.Length > 2)
    {
        //добавляем все слова с писок для последующего поиска индексов вхождения слов
        listOfAllWords.Add(s);
        //добавляем уникальные слова в список для последующего перебора и поиска их в общем списке слов
        uniqueWordSet.Add(s);
    }
}

//сортируем список дл ябыстрого поиска слов и их индекса
listOfAllWords.Sort();


foreach (var item in uniqueWordSet)
{
    //находим первый и последний индекс вхождения указанного слова в отсортированном списке
    var firstIndex = listOfAllWords.IndexOf(item);
    var lastIndex = listOfAllWords.LastIndexOf(item);
    //выщитываем кол-во элементов исходи из индекса
    int count = (lastIndex - firstIndex) + 1;
    //добавляем уникальное слова и его кол-во в словарь для послеующей обрадотки
    countWords.Add(item, count);
}

//сортируем словарь по значению, и показываем первые 10 строк
int i  = 1;
foreach (var item in (countWords.OrderByDescending(x => x.Value)))
{
    Console.WriteLine("Слово \"{0}\" встречается в тексте {1} раз",item.Key, item.Value);
    if (i == 10) return;
    i++;
}

