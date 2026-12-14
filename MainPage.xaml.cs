namespace FrameLab;

public partial class MainPage : ContentPage
{
    // Одна и та же точка отсчета для XAML и кнопки очистки.
    public static DateTime FirstDay { get; } = DateTime.Today.AddDays(1);
    public static DateTime StartDay => FirstDay.AddDays(6);
    public static DateTime LastDay => FirstDay.AddDays(89);

    private bool updating = true;
    private bool attempted;
    private bool scrollPending;

    public MainPage()
    {
        InitializeComponent();
        TopicPicker.SelectedIndex = 0;
        PageScroll.PropertyChanged += OnPageScrollChanged;
        updating = false;
    }

    private bool ValidateContacts()
    {
        NameError.IsVisible = !Questionnaire.ValidName(NameEntry.Text);
        EmailError.IsVisible = !Questionnaire.ValidEmail(EmailEntry.Text);
        return !NameError.IsVisible && !EmailError.IsVisible;
    }

    private void OnAnswerChanged(object? sender, EventArgs e)
    {
        if (updating) return;

        // Сводка относится только к тому набору ответов, с которым ее открыли.
        scrollPending = false;
        ResultBlock.IsVisible = false;
        AnswersLabel.Text = string.Empty;
        if (attempted) ValidateContacts();
    }

    private void OnTripodTapped(object? sender, TappedEventArgs e) =>
        TripodCheck.IsChecked = !TripodCheck.IsChecked;

    private void OnReflectorTapped(object? sender, TappedEventArgs e) =>
        ReflectorCheck.IsChecked = !ReflectorCheck.IsChecked;

    private async void OnShowClicked(object? sender, EventArgs e)
    {
        attempted = true;
        if (!ValidateContacts())
        {
            var firstInvalid = NameError.IsVisible ? NameEntry : EmailEntry;
            await PageScroll.ScrollToAsync(firstInvalid, ScrollToPosition.Center, true);
            firstInvalid.Focus();
            return;
        }

        NameEntry.Unfocus();
        EmailEntry.Unfocus();
        NotesEditor.Unfocus();
        var level = RegularRadio.IsChecked ? RegularRadio :
                    BasicRadio.IsChecked ? BasicRadio : BeginnerRadio;
        var answers = new Questionnaire(
            NameEntry.Text.Trim(), EmailEntry.Text.Trim(),
            TopicPicker.SelectedItem?.ToString() ?? "Тема не выбрана",
            SessionDate.Date ?? StartDay, (int)ParticipantsStepper.Value,
            level.Content.ToString()!, LoanSwitch.IsToggled, TripodCheck.IsChecked,
            ReflectorCheck.IsChecked, NotesEditor.Text ?? string.Empty);

        AnswersLabel.Text = answers.Summary();
        if (ResultBlock.IsVisible)
        {
            await PageScroll.ScrollToAsync(ResultBlock, ScrollToPosition.Start, true);
            return;
        }

        // У скрытой сводки еще нет координат. Дождемся перерасчета высоты страницы.
        scrollPending = true;
        ResultBlock.IsVisible = true;
    }

    private void OnPageScrollChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (!scrollPending || e.PropertyName != nameof(ScrollView.ContentSize)) return;
        scrollPending = false;
        Dispatcher.Dispatch(async () =>
        {
            if (ResultBlock.IsVisible)
                await PageScroll.ScrollToAsync(ResultBlock, ScrollToPosition.Start, true);
        });
    }

    private async void OnClearClicked(object? sender, EventArgs e)
    {
        // Пока восстанавливаем значения, обработчики отдельных полей не нужны.
        updating = true;
        attempted = false;
        scrollPending = false;
        NameEntry.Text = EmailEntry.Text = NotesEditor.Text = string.Empty;
        TopicPicker.SelectedIndex = 0;
        SessionDate.Date = StartDay;
        ParticipantsStepper.Value = 1;
        BeginnerRadio.IsChecked = true;
        LoanSwitch.IsToggled = TripodCheck.IsChecked = ReflectorCheck.IsChecked = false;
        NameError.IsVisible = EmailError.IsVisible = ResultBlock.IsVisible = false;
        AnswersLabel.Text = string.Empty;
        updating = false;
        await PageScroll.ScrollToAsync(0, 0, true);
    }
}
