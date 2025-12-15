namespace ActivityTracker.Tests
{
    public class ActivityTrackerTest
    {
        [Fact]
        public void NewTracker_ShouldStartWithZeroSteps()
        {
            var tracker = new ActivityTracker(dailyGoal: 10000);

            Assert.Equal(0, tracker.Steps);
            Assert.Equal(10000, tracker.DailyGoal);
        }
        [Fact]
        public void AddSteps_ShouldIncreaseStepCount()
        {
            var tracker = new ActivityTracker(5000);

            tracker.AddSteps(1200);

            Assert.Equal(1200, tracker.Steps);
        }
        [Fact]
        public void AddSteps_NegativeValue_ShouldThrow()
        {
            var tracker = new ActivityTracker(3000);

            Assert.Throws<ArgumentException>(() => tracker.AddSteps(-10));
        }
        [Fact]
        public void ResetDay_ShouldSetStepsToZero()
        {
            var tracker = new ActivityTracker(5000);
            tracker.AddSteps(3000);

            tracker.ResetDay();

            Assert.Equal(0, tracker.Steps);
        }
        [Fact]
        public void GetProgress_ShouldReturnPercent()
        {
            var tracker = new ActivityTracker(4000);
            tracker.AddSteps(2000);

            var progress = tracker.GetProgress();

            Assert.Equal(50, progress);
        }

    }

}