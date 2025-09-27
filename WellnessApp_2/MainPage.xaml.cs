namespace WellnessApp_2
{
    public partial class MainPage : ContentPage
    {
        string selectedGender = "Male";

        public MainPage()
        {
            InitializeComponent();
            HighlightGender();
        }

        void OnMaleTapped(object sender, EventArgs e)
        {
            selectedGender = "Male";
            HighlightGender();
        }

        void OnFemaleTapped(object sender, EventArgs e)
        {
            selectedGender = "Female";
            HighlightGender();
        }

        void HighlightGender()
        {
            MaleImage.Opacity = selectedGender == "Male" ? 1 : 0.5;
            FemaleImage.Opacity = selectedGender == "Female" ? 1 : 0.5;
        }

        void OnSliderChanged(object sender, ValueChangedEventArgs e)
        {
            SleepLabel.Text = $"{SleepSlider.Value:F1} h";
            StressLabel.Text = $"{StressSlider.Value:F0}";
            ActivityLabel.Text = $"{ActivitySlider.Value:F0} min";
        }

        async void OnNextClicked(object sender, EventArgs e)
        {
            double sleep = SleepSlider.Value;
            double stress = StressSlider.Value;
            double activity = ActivitySlider.Value;

            await Navigation.PushAsync(new ResultPage(selectedGender, sleep, stress, activity));
        }
    }
}