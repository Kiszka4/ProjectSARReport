namespace ProjectSARReport.Options
{
    public class RiskOptions
    {
        public decimal ReportingThresholdUsd { get; set; } = 10000m;
        public decimal StructuringBandRatio { get; set; } = 0.9m;
        public int SuspiciousScore { get; set; } = 70;
        public int ModerateFrom { get; set; } = 30;
        public int ElevatedFrom { get; set; } = 50;
        public int HighValuePoints { get; set; } = 25;
        public int WatchlistPoints { get; set; } = 50;
        public int HighFrequencyPoints { get; set; } = 20;
        public int HighFrequencyCount { get; set; } = 5;
        public int HighFrequencyWindowHours { get; set; } = 1;
        public int StructuringPoints { get; set; } = 30;
        public int StructuringCount { get; set; } = 3;
        public int StructuringWindowHours { get; set; } = 24;
        public int MultipleRecipientsPoints { get; set; } = 15;
        public int MultipleRecipientsCount { get; set; } = 5;
        public int MultipleRecipientsWindowHours { get; set; } = 24;
    }
}
