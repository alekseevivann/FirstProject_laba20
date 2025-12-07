using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace FirstProject;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    async void OnLoginClicked(object sender, EventArgs e)
    {
        try
        {
            string savedPassword = await SecureStorage.GetAsync("app_password");

            if (string.IsNullOrEmpty(savedPassword))
            {
                await DisplayAlert("Информация", "Пароль еще не установлен. Установите пароль.", "OK");
                return;
            }

            if (passwordEntry.Text == savedPassword)
            {
                await Navigation.PushAsync(new NotesListPage());
                passwordEntry.Text = string.Empty;
            }
            else
            {
                await DisplayAlert("Ошибка", "Неверный пароль", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Ошибка входа: {ex.Message}", "OK");
        }
    }

    async void OnSetPasswordClicked(object sender, EventArgs e)
    {
        try
        {
            string result = await DisplayPromptAsync(
                "Установка пароля",
                "Введите новый пароль:",
                "Установить",
                "Отмена",
                maxLength: 20);

            if (!string.IsNullOrEmpty(result))
            {
                await SecureStorage.SetAsync("app_password", result);
                await DisplayAlert("Успешно", "Пароль установлен", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Ошибка установки пароля: {ex.Message}", "OK");
        }
    }
}