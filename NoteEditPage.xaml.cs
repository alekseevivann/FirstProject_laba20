using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using System.Text.Json;
using System.Text.Encodings.Web;

namespace FirstProject;

public partial class NoteEditPage : ContentPage
{
    private Note currentNote;
    private List<Note> notes = new List<Note>();

    public NoteEditPage(Note note)
    {
        try
        {
            InitializeComponent();

            
            currentNote = note ?? new Note();

            /
            LoadNotesList();

            
            titleEntry.Text = currentNote.Title ?? "";
            contentEditor.Text = currentNote.Content ?? "";

            
            saveButton.IsEnabled = !string.IsNullOrWhiteSpace(currentNote.Title);

            
            titleEntry.Focus();
        }
        catch (Exception ex)
        {
            DisplayAlert("Ошибка", $"Ошибка загрузки: {ex.Message}", "OK");
        }
    }

    private void LoadNotesList()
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
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка загрузки списка заметок: {ex.Message}");
        }
    }

    void OnTextChanged(object sender, EventArgs e)
    {
        
        saveButton.IsEnabled = !string.IsNullOrWhiteSpace(titleEntry.Text?.Trim());
    }

    async void OnSaveClicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(titleEntry.Text))
            {
                await DisplayAlert("Ошибка", "Введите заголовок заметки", "OK");
                titleEntry.Focus();
                return;
            }

            
            currentNote.Title = titleEntry.Text.Trim();
            currentNote.Content = contentEditor.Text?.Trim() ?? "";
            currentNote.ModifiedDate = DateTime.Now;

            
            if (currentNote.Id == 0)
            {
                
                currentNote.Id = notes.Count > 0 ? notes.Max(n => n.Id) + 1 : 1;
                notes.Add(currentNote);
            }
            else
            {
                
                var existingNote = notes.FirstOrDefault(n => n.Id == currentNote.Id);
                if (existingNote != null)
                {
                    existingNote.Title = currentNote.Title;
                    existingNote.Content = currentNote.Content;
                    existingNote.ModifiedDate = currentNote.ModifiedDate;
                }
            }

            
            SaveNotes();

            
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось сохранить заметку: {ex.Message}", "OK");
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
            Console.WriteLine($"Ошибка сохранения: {ex.Message}");
        }
    }

    async void OnCancelClicked(object sender, EventArgs e)
    {
        try
        {
            bool hasChanges = (titleEntry.Text?.Trim() != currentNote.Title) ||
                             (contentEditor.Text?.Trim() != currentNote.Content);

            if (hasChanges)
            {
                bool confirm = await DisplayAlert(
                    "Подтверждение",
                    "Есть несохраненные изменения. Выйти без сохранения?",
                    "Выйти",
                    "Отмена");

                if (!confirm)
                    return;
            }

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Ошибка при отмене: {ex.Message}", "OK");
        }
    }
}