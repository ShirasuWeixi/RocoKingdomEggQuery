namespace RocoKingdomEggQuery.Models
{
    public class CategoryModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public double Ak { get; set; }

        public double Bk { get; set; }

        public double SigmaK { get; set; }

        public double PriorProbability { get; set; }

        public double MinSize { get; set; }

        public double MaxSize { get; set; }

        public int SampleCount { get; set; }

        public double PosteriorProbability { get; set; }

        public bool IsTopResult { get; set; }
    }
}