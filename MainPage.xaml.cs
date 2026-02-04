namespace BreakTimeReminder;
public partial class MainPage : ContentPage
{

    private bool flashOn = false;
    private bool flashing = false; 
    private int minutesLeft = 0;
    
    public MainPage()
    {
        InitializeComponent();
        Title = "Break Time Reminder";
        
        Dispatcher.StartTimer(TimeSpan.FromMinutes(1), () =>
            {
                if (minutesLeft > 0)
                {
                    minutesLeft--;
                    lblDisplay.Text = minutesLeft + " minute(s) left";
                }

                if (minutesLeft == 0)
                {
                    lblDisplay.Text = "Time is up!";
                    StartFlash();
                }
                return true;
            });
    }

    private void StartFlash()
    {
        if (flashing) return;
        flashing = true;
        Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            if (flashOn)
            {
                flashOn = false;
                ftmMain.Background = Colors.White;
            }
            else
            {
                flashOn = true;
                ftmMain.Background = Colors.Tomato;
            }

            return true;
        });
    }

    private void btnTake5_OnClicked(object sender, EventArgs e)
    {
        minutesLeft = 5;
        lblDisplay.Text = minutesLeft + " minutes left";
    }

    private void btnTake10_OnClicked(object sender, EventArgs e)
    {
        minutesLeft = 10;
        lblDisplay.Text = minutesLeft + " minutes left";
    }
    
    private void btnTake15_OnClicked(object sender, EventArgs e)
    {
        minutesLeft = 15;
        lblDisplay.Text = minutesLeft + " minutes left";
    }
}