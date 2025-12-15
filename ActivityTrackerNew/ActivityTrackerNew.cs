namespace ActivityTrackerApp
{
    public class ActivityTracker
    {
        public int Steps { get; private set; }
        public int DailyGoal { get; }

        public ActivityTracker(int dailyGoal)
        {
            DailyGoal = dailyGoal;
            Steps = 0;
        }
        public void AddSteps(int steps)
        {
            if (steps < 0)
                throw new ArgumentException("Steps cannot be negative.");

            Steps += steps;
        }
        public void ResetDay()
        {
            Steps = 0;
        }
        public int GetProgress()
        {
            if (DailyGoal == 0) return 100;
            return (int)((double)Steps / DailyGoal * 100);
        }
    }

}
