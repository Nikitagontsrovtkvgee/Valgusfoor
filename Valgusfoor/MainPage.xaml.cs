namespace Valgusfoor;

public partial class MainPage : ContentPage
{
    private bool isOn = false;
    private bool isNightMode = false; // Флаг для ночного режима

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnTurnOnClicked(object sender, EventArgs e)
    {
        isNightMode = false; // Останавливаем мигание
        isOn = true;
        redCircle.Fill = Colors.Red;
        yellowCircle.Fill = Colors.Yellow;
        greenCircle.Fill = Colors.Green;
        statusLabel.Text = "Foor on sees";
    }

    private void OnTurnOffClicked(object sender, EventArgs e)
    {
        isNightMode = false; // Останавливаем мигание
        isOn = false;
        redCircle.Fill = Colors.Gray;
        yellowCircle.Fill = Colors.Gray;
        greenCircle.Fill = Colors.Gray;
        statusLabel.Text = "Lülita esmalt foor sisse";
    }

    // ЛОГИКА НОЧНОГО РЕЖИМА
    private async void OnNightModeClicked(object sender, EventArgs e)
    {
        if (isNightMode) return; // Чтобы не запускать несколько циклов сразу

        isOn = true;
        isNightMode = true;
        statusLabel.Text = "Öörežiim aktiveeritud";

        redCircle.Fill = Colors.Gray;
        greenCircle.Fill = Colors.Gray;

        // Мигаем желтым, пока активен режим
        while (isNightMode)
        {
            yellowCircle.Fill = Colors.Yellow;
            await Task.Delay(500); // Половина секунды горит

            if (!isNightMode) break;

            yellowCircle.Fill = Colors.DimGray; // Гаснет
            await Task.Delay(500);
        }
    }

    private async void OnLightTapped(object sender, EventArgs e)
    {
        if (!isOn)
        {
            statusLabel.Text = "Lülita esmalt foor sisse";
            return;
        }

        var circle = (Microsoft.Maui.Controls.Shapes.Ellipse)sender;

        // Анимация из доп. задания
        await circle.ScaleTo(1.2, 150);
        await circle.ScaleTo(1.0, 150);

        if (circle == redCircle) statusLabel.Text = "Seisa!";
        else if (circle == yellowCircle) statusLabel.Text = "Valmista!";
        else if (circle == greenCircle) statusLabel.Text = "Sõida!";
    }
}