namespace RocoKingdomEggQuery.Models
{
    public class OutlierModel
    {
        public string RecordId { get; set; } = string.Empty;

        public double Length { get; set; }

        public double Weight { get; set; }

        public string Name { get; set; } = string.Empty;

        public double PredictedWeight { get; set; }

        public double Residual { get; set; }

        public double Sigma { get; set; }

        public string Instruction { get; set; } = string.Empty;
    }
}