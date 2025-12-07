using Microsoft.ML.Data;

namespace price_predictor_api
{
    public class HousingInputDTO
    {
        public float CRIM { get; set; }
        public float ZN { get; set; }
        public float INDUS { get; set; }
        public float CHAS { get; set; }
        public float NOX { get; set; }
        public float RM { get; set; }
        public float AGE { get; set; }
        public float DIS { get; set; }
        public float RAD { get; set; }
        public float TAX { get; set; }
        public float PTRATIO { get; set; }
        public float LSTAT { get; set; }
    }

    public class HousingOutputDTO
    {
        [ColumnName("Score")]
        public float Price { get; set; }

    }
}