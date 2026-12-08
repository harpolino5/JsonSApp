namespace JsonSApp;

public partial class LessonEditPage : ContentPage
{
    private Lesson editedLesson;
    private Action<Lesson> actionAfterSave;

    public LessonEditPage(Lesson? lessonToEdit, Action<Lesson> actionAfterSave)
    {
        InitializeComponent();

        this.actionAfterSave = actionAfterSave;

        if (lessonToEdit == null)
        {
            editedLesson = new Lesson();
        }
        else
        {
            editedLesson = lessonToEdit;
            dayEntry.Text = lessonToEdit.Day;
            timeEntry.Text = lessonToEdit.Time;
            subjectEntry.Text = lessonToEdit.Subject;
            typeEntry.Text = lessonToEdit.Type;
            teacherEntry.Text = lessonToEdit.Teacher;
            roomEntry.Text = lessonToEdit.Room;
            groupEntry.Text = lessonToEdit.Group;
            weekEntry.Text = lessonToEdit.Week;
            noteEntry.Text = lessonToEdit.Note;
        }
    }

    private bool IsTimeCorrect(string timeText)
    {
        if (timeText.Length != 5 || timeText[2] != ':')
        {
            return false;
        }

        int hours;
        int minutes;
        bool hoursAreNumber = int.TryParse(timeText.Substring(0, 2), out hours);
        bool minutesAreNumber = int.TryParse(timeText.Substring(3, 2), out minutes);
        if (hoursAreNumber == false || minutesAreNumber == false)
        {
            return false;
        }

        return hours >= 0 && hours <= 23 && minutes >= 0 && minutes <= 59;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        string day = (dayEntry.Text ?? "").Trim();
        string time = (timeEntry.Text ?? "").Trim();
        string subject = (subjectEntry.Text ?? "").Trim();
        string teacher = (teacherEntry.Text ?? "").Trim();
        string room = (roomEntry.Text ?? "").Trim();
        string group = (groupEntry.Text ?? "").Trim();

        if (day == "" || time == "" || subject == "" || teacher == "" || room == "" || group == "")
        {
            await DisplayAlert("Помилка",
                "Заповніть обов'язкові поля: день, час, предмет, викладач, аудиторія, група.", "OK");
            return;
        }

        if (IsTimeCorrect(time) == false)
        {
            await DisplayAlert("Помилка", "Час має бути у форматі ГГ:хх, наприклад 08:30.", "OK");
            return;
        }

        editedLesson.Day = day;
        editedLesson.Time = time;
        editedLesson.Subject = subject;
        editedLesson.Type = (typeEntry.Text ?? "").Trim();
        editedLesson.Teacher = teacher;
        editedLesson.Room = room;
        editedLesson.Group = group;
        editedLesson.Week = (weekEntry.Text ?? "").Trim();
        editedLesson.Note = (noteEntry.Text ?? "").Trim();

        await Navigation.PopModalAsync();
        actionAfterSave(editedLesson);
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}