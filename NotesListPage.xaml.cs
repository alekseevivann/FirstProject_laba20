using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using System.Text.Json;
using System.Text.Encodings.Web;

namespace FirstProject;

public partial class NotesListPage : ContentPage
{
    private List<Note> notes = new List<Note>();

    public NotesListPage()
    {
        try
        {
            InitializeComponent();
            LoadNotes();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка в конструкторе NotesListPage: {ex.Message}");
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadNotes();
    }

    private void LoadNotes()
    {
        try
        {
            string filePath = Path.Combine(FileSystem.AppDataDirectory, "notes.json");

            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                if (!string.IsNullOrEmpty(json))
                {
                    var options = new JsonSerializerOptions
                    {
                        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                    };
                    notes = JsonSerializer.Deserialize<List<Note>>(json, options) ?? new List<Note>();
                }
            }

            notesCollectionView.ItemsSource = notes;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка загрузки заметок: {ex.Message}");
            notes = new List<Note>();
            notesCollectionView.ItemsSource = notes;
        }
    }

    private void SaveNotes()
    {
        try
        {
            string filePath = Path.Combine(FileSystem.AppDataDirectory, "notes.json");
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string json = JsonSerializer.Serialize(notes, options);
            File.WriteAllText(filePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка сохранения заметок: {ex.Message}");
        }
    }

    async void OnAddNoteClicked(object sender, EventArgs e)
    {
        try
        {
            await Navigation.PushAsync(new NoteEditPage(new Note()));
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось создать заметку: {ex.Message}", "OK");
        }
    }

    async void OnEditClicked(object sender, EventArgs e)
    {
        try
        {
            if (sender is Button button && button.CommandParameter is Note note)
            {
                await Navigation.PushAsync(new NoteEditPage(note));
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось открыть заметку: {ex.Message}", "OK");
        }
    }

    async void OnDeleteClicked(object sender, EventArgs e)
    {
        try
        {
            if (sender is Button button && button.CommandParameter is Note note)
            {
                bool confirm = await DisplayAlert(
                    "Подтверждение",
                    $"Удалить заметку \"{note.Title}\"?",
                    "Удалить",
                    "Отмена");

                if (confirm)
                {
                    notes.Remove(note);
                    SaveNotes();
                    LoadNotes();
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось удалить заметку: {ex.Message}", "OK");
        }
    }

    async void OnLogoutClicked(object sender, EventArgs e)
    {
        try
        {
            await Navigation.PopToRootAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Ошибка выхода: {ex.Message}", "OK");
        }
    }
}