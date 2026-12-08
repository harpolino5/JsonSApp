using System.Text.Json;

namespace JsonSApp;

public partial class MainPage : ContentPage
{
    private ScheduleDocument scheduleDocument = new ScheduleDocument();
    private List<Lesson> shownLessons = new List<Lesson>();
    private Lesson? selectedLesson = null;
    private string currentFilePath = "";
    private bool hasUnsavedChanges = false;

    public MainPage()
    {
        InitializeComponent();

        criterionPicker.Items.Add("Усі поля");
        criterionPicker.Items.Add("День");
        criterionPicker.Items.Add("Предмет");
        criterionPicker.Items.Add("Викладач");
        criterionPicker.Items.Add("Аудиторія");
        criterionPicker.Items.Add("Група");
        criterionPicker.SelectedIndex = 0;

        ShowAllLessons();
    }

    private async void OnOpenClicked(object sender, EventArgs e)
    {
        if (hasUnsavedChanges)
        {
            bool continueOpening = await DisplayAlert("Незбережені зміни",
                "Є незбережені зміни. Відкрити інший файл?", "Так", "Ні");
            if (continueOpening == false)
            {
                return;
            }
        }

        FileResult? pickedFile = await FilePicker.Default.PickAsync();
        if (pickedFile == null)
        {
            return;
        }

        try
        {
            string jsonText = File.ReadAllText(pickedFile.FullPath);
            ScheduleDocument? loadedDocument = JsonSerializer.Deserialize<ScheduleDocument>(jsonText);
            if (loadedDocument == null)
            {
                await DisplayAlert("Помилка", "Файл порожній.", "OK");
                return;
            }

            FixEmptyValues(loadedDocument);

            scheduleDocument = loadedDocument;
            currentFilePath = pickedFile.FullPath;
            hasUnsavedChanges = false;
            selectedLesson = null;
            ShowAllLessons();
        }
        catch (JsonException)
        {
            await DisplayAlert("Помилка", "Файл має неправильний формат JSON.", "OK");
        }
        catch (Exception exception)
        {
            await DisplayAlert("Помилка", exception.Message, "OK");
        }
    }

    private void FixEmptyValues(ScheduleDocument document)
    {
        if (document.University == null)
        {
            document.University = "";
        }
        if (document.Year == null)
        {
            document.Year = "";
        }
        if (document.Lessons == null)
        {
            document.Lessons = new List<Lesson>();
        }

        for (int index = 0; index < document.Lessons.Count; index++)
        {
            Lesson lesson = document.Lessons[index];
            if (lesson == null)
            {
                document.Lessons[index] = new Lesson();
                continue;
            }

            if (lesson.Day == null) lesson.Day = "";
            if (lesson.Time == null) lesson.Time = "";
            if (lesson.Subject == null) lesson.Subject = "";
            if (lesson.Type == null) lesson.Type = "";
            if (lesson.Teacher == null) lesson.Teacher = "";
            if (lesson.Room == null) lesson.Room = "";
            if (lesson.Group == null) lesson.Group = "";
            if (lesson.Week == null) lesson.Week = "";
            if (lesson.Note == null) lesson.Note = "";
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (currentFilePath == "")
        {
            await SaveToNewFile();
        }
        else
        {
            await SaveToFile(currentFilePath);
        }
    }

    private async void OnSaveAsClicked(object sender, EventArgs e)
    {
        await SaveToNewFile();
    }

    private async Task SaveToNewFile()
    {
        string? newName = await DisplayPromptAsync("Зберегти як",
            "Введіть назву файлу (без .json):", "Зберегти", "Скасувати", "schedule");
        string cleanName = (newName ?? "").Trim();
        if (cleanName == "")
        {
            return;
        }

        string documentsFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        string newPath = Path.Combine(documentsFolder, cleanName + ".json");
        await SaveToFile(newPath);
        currentFilePath = newPath;
        UpdateStatus();
    }

    private async Task SaveToFile(string filePath)
    {
        try
        {
            JsonSerializerOptions options = new JsonSerializerOptions();
            options.WriteIndented = true;
            options.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;

            string jsonText = JsonSerializer.Serialize(scheduleDocument, options);
            File.WriteAllText(filePath, jsonText);

            hasUnsavedChanges = false;
            UpdateStatus();
            await DisplayAlert("Збережено", "Файл збережено:\n" + filePath, "OK");
        }
        catch (Exception exception)
        {
            await DisplayAlert("Помилка", "Не вдалося зберегти файл:\n" + exception.Message, "OK");
        }
    }

    private void ShowAllLessons()
    {
        shownLessons = new List<Lesson>(scheduleDocument.Lessons);
        DrawTable();
        UpdateStatus();
    }

    private void DrawTable()
    {
        tableGrid.Children.Clear();
        tableGrid.RowDefinitions.Clear();
        tableGrid.ColumnDefinitions.Clear();

        string[] headers = { "День", "Час", "Предмет", "Тип", "Викладач", "Аудиторія", "Група", "Тиждень", "Примітка" };

        for (int column = 0; column < headers.Length; column++)
        {
            tableGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(110)));
        }

        tableGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        for (int column = 0; column < headers.Length; column++)
        {
            Label headerLabel = new Label();
            headerLabel.Text = headers[column];
            headerLabel.FontAttributes = FontAttributes.Bold;
            headerLabel.BackgroundColor = Colors.LightGray;
            headerLabel.TextColor = Colors.Black;
            headerLabel.Padding = 4;
            tableGrid.Add(headerLabel, column, 0);
        }

        for (int row = 0; row < shownLessons.Count; row++)
        {
            Lesson lesson = shownLessons[row];
            tableGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

            string[] cellTexts =
            {
                lesson.Day, lesson.Time, lesson.Subject, lesson.Type, lesson.Teacher,
                lesson.Room, lesson.Group, lesson.Week, lesson.Note
            };

            for (int column = 0; column < cellTexts.Length; column++)
            {
                Label cellLabel = new Label();
                cellLabel.Text = cellTexts[column];
                cellLabel.Padding = 4;
                cellLabel.TextColor = Colors.Black;
                if (lesson == selectedLesson)
                {
                    cellLabel.BackgroundColor = Colors.LightBlue;
                }
                else
                {
                    cellLabel.BackgroundColor = Colors.White;
                }

                TapGestureRecognizer tapRecognizer = new TapGestureRecognizer();
                tapRecognizer.Tapped += (tapSender, tapArgs) =>
                {
                    selectedLesson = lesson;
                    DrawTable();
                };
                cellLabel.GestureRecognizers.Add(tapRecognizer);

                tableGrid.Add(cellLabel, column, row + 1);
            }
        }
    }

    private void UpdateStatus()
    {
        string fileName = "новий файл";
        if (currentFilePath != "")
        {
            fileName = Path.GetFileName(currentFilePath);
        }

        string text = "Файл: " + fileName
            + " | Показано: " + shownLessons.Count + " з " + scheduleDocument.Lessons.Count;
        if (hasUnsavedChanges)
        {
            text = text + " | Є незбережені зміни";
        }
        statusLabel.Text = text;
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        LessonEditPage editPage = new LessonEditPage(null, OnLessonAdded);
        await Navigation.PushModalAsync(editPage);
    }

    private void OnLessonAdded(Lesson newLesson)
    {
        scheduleDocument.Lessons.Add(newLesson);
        hasUnsavedChanges = true;
        ShowAllLessons();
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (selectedLesson == null)
        {
            await DisplayAlert("Увага", "Спочатку натисніть на заняття в таблиці.", "OK");
            return;
        }

        LessonEditPage editPage = new LessonEditPage(selectedLesson, OnLessonEdited);
        await Navigation.PushModalAsync(editPage);
    }

    private void OnLessonEdited(Lesson editedLesson)
    {
        hasUnsavedChanges = true;
        DrawTable();
        UpdateStatus();
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (selectedLesson == null)
        {
            await DisplayAlert("Увага", "Спочатку натисніть на заняття в таблиці.", "OK");
            return;
        }

        bool confirmed = await DisplayAlert("Видалення",
            "Видалити заняття «" + selectedLesson.Subject + "»?", "Так", "Ні");
        if (confirmed == false)
        {
            return;
        }

        scheduleDocument.Lessons.Remove(selectedLesson);
        selectedLesson = null;
        hasUnsavedChanges = true;
        ShowAllLessons();
    }

    private void OnSearchClicked(object sender, EventArgs e)
    {
        string searchText = (searchEntry.Text ?? "").Trim();
        if (searchText == "")
        {
            ShowAllLessons();
            return;
        }

        string criterion = criterionPicker.SelectedItem?.ToString() ?? "Усі поля";
        StringComparison ignoreCase = StringComparison.OrdinalIgnoreCase;
        List<Lesson> foundLessons;

        if (criterion == "День")
        {
            foundLessons = scheduleDocument.Lessons
                .Where(lesson => lesson.Day.Contains(searchText, ignoreCase)).ToList();
        }
        else if (criterion == "Предмет")
        {
            foundLessons = scheduleDocument.Lessons
                .Where(lesson => lesson.Subject.Contains(searchText, ignoreCase)).ToList();
        }
        else if (criterion == "Викладач")
        {
            foundLessons = scheduleDocument.Lessons
                .Where(lesson => lesson.Teacher.Contains(searchText, ignoreCase)).ToList();
        }
        else if (criterion == "Аудиторія")
        {
            foundLessons = scheduleDocument.Lessons
                .Where(lesson => lesson.Room.Contains(searchText, ignoreCase)).ToList();
        }
        else if (criterion == "Група")
        {
            foundLessons = scheduleDocument.Lessons
                .Where(lesson => lesson.Group.Contains(searchText, ignoreCase)).ToList();
        }
        else
        {
            foundLessons = scheduleDocument.Lessons
                .Where(lesson => lesson.Day.Contains(searchText, ignoreCase)
                    || lesson.Subject.Contains(searchText, ignoreCase)
                    || lesson.Teacher.Contains(searchText, ignoreCase)
                    || lesson.Room.Contains(searchText, ignoreCase)
                    || lesson.Group.Contains(searchText, ignoreCase)
                    || lesson.Type.Contains(searchText, ignoreCase)
                    || lesson.Note.Contains(searchText, ignoreCase))
                .ToList();
        }

        shownLessons = foundLessons;
        DrawTable();
        UpdateStatus();
    }

    private void OnResetClicked(object sender, EventArgs e)
    {
        searchEntry.Text = "";
        criterionPicker.SelectedIndex = 0;
        ShowAllLessons();
    }

    private async void OnAboutClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Про програму",
            "Диспетчер розкладу (JSON)\nЛабораторна робота №3\nАвтор: Юлія Акімова", "OK");
    }

    private async void OnExitClicked(object sender, EventArgs e)
    {
        string question = "Вийти з програми?";
        if (hasUnsavedChanges)
        {
            question = "Є незбережені зміни. Вийти без збереження?";
        }

        bool confirmed = await DisplayAlert("Вихід", question, "Так", "Ні");
        if (confirmed)
        {
            Application.Current?.Quit();
        }
    }
}