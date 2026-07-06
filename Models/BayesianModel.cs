namespace RocoKingdomEggQuery.Models
{
    public class BayesianModel
    {
        public string ModelName { get; set; } = string.Empty;

        public string CreatedAt { get; set; } = string.Empty;

        public int TotalSamples { get; set; }

        public int TotalCategories { get; set; }

        public List<CategoryModel> CategoryModels { get; set; } = [];

        public List<OutlierModel> Outliers { get; set; } = [];

        public int TrainingDurationMs { get; set; }
    }
}