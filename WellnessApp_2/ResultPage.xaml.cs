namespace WellnessApp_2
{
    public partial class ResultPage : ContentPage
    {
        string gender;
        string status;

        public ResultPage(string gender, double sleep, double stress, double activity)
        {
            InitializeComponent();
            this.gender = gender;

            int score = CalculateScore(sleep, stress, activity);
            ScoreLabel.Text = score.ToString();
            status = GetStatus(score);
            StatusLabel.Text = $"Status: {status}";
        }

        int CalculateScore(double sleep, double stress, double activity)
        {
            double sleepScore = (sleep / 8.0) * 30;
            double stressScore = ((10 - stress) / 10.0) * 30;
            double activityScore = (activity / 60.0) * 40;
            return (int)Math.Min(100, sleepScore + stressScore + activityScore);
        }

        string GetStatus(int score)
        {
            if (score >= 80) return "Excellent";
            if (score >= 60) return "Good";
            if (score >= 40) return "Fair";
            return "Poor";
        }

        async void OnRecommendationsClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RecommendationPage(status, gender));
        }

        async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync(); // Back to Page 1
        }
    }
}