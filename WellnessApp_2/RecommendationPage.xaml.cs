namespace WellnessApp_2
{
    public partial class RecommendationPage : ContentPage
    {
        public RecommendationPage(string status, string gender)
        {
            InitializeComponent();
            RecommendationLabel.Text = GetRecommendations(status, gender);
        }

        string GetRecommendations(string status, string gender)
        {
            if (status == "Excellent")
            {
                return gender == "Male"
                    ? "Maintain routine; include resistance training 2–3×/week; ensure protein intake across meals."
                    : "Keep strong habits; add yoga/pilates for recovery; prioritize calcium + vitamin D intake.";
            }
            if (status == "Good")
            {
                return gender == "Male"
                    ? "Earlier bedtime for recovery; add 15 min light cardio/stretching; maintain hydration."
                    : "Balanced breakfast; add 15 min walking; focus on iron-rich foods if feeling low.";
            }
            if (status == "Fair")
            {
                return gender == "Male"
                    ? "Aim for +1 hour sleep; reduce caffeine after noon; schedule light mobility/easy walk."
                    : "Improve sleep consistency; reduce evening screen time; add calming routines (meditation/journaling).";
            }
            return gender == "Male"
                ? "Rest today; avoid strenuous workouts; hydrate and take 20–30 min gentle walk."
                : "Prioritize rest/self-care; short nap if possible; gentle yoga/stretching only.";
        }

        async void OnBackToResultsClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync(); // Back to Page 2
        }

        async void OnBackToInputsClicked(object sender, EventArgs e)
        {
            await Navigation.PopToRootAsync(); // Back to Page 1
        }
    }
}